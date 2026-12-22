using Microsoft.EntityFrameworkCore;
using UniEvent.Data;
using UniEvent.Models;
using UniEvent.Repositories;
using Xunit;

namespace UniEvent.Tests;

public class RepositoryCrudTests
{
    private static ApplicationDbContext CreateDbContext(string dbName)
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;

        return new ApplicationDbContext(options);
    }

    [Fact]
    public async Task Repository_AddAsync_ShouldPersistSingleEvent()
    {
        await using var context = CreateDbContext(nameof(Repository_AddAsync_ShouldPersistSingleEvent));
        var repository = new Repository<Event>(context);

        var newEvent = new Event
        {
            Title = "AI Symposium",
            Description = "Annual AI showcase",
            Date = DateTime.UtcNow.AddDays(10),
            Venue = "Main Hall",
            Category = "Technology",
            OrganizerId = "org-1",
            Status = EventStatus.Pending
        };

        await repository.AddAsync(newEvent);

        var saved = await context.Events.FirstOrDefaultAsync(e => e.Title == "AI Symposium");
        Assert.NotNull(saved);
        Assert.True(saved.Id > 0);
        Assert.Equal("Main Hall", saved.Venue);
    }

    [Fact]
    public async Task Repository_GetByIdAsync_ShouldReturnEventWhenExistsAndNullWhenMissing()
    {
        await using var context = CreateDbContext(nameof(Repository_GetByIdAsync_ShouldReturnEventWhenExistsAndNullWhenMissing));
        var repository = new Repository<Event>(context);

        var ev = new Event
        {
            Title = "Cloud Summit",
            Description = "Azure architecture talk",
            Date = DateTime.UtcNow.AddDays(7),
            Venue = "Auditorium",
            OrganizerId = "org-1"
        };
        await repository.AddAsync(ev);

        var found = await repository.GetByIdAsync(ev.Id);
        var missing = await repository.GetByIdAsync(99999);

        Assert.NotNull(found);
        Assert.Equal("Cloud Summit", found.Title);
        Assert.Null(missing);
    }

    [Fact]
    public async Task Repository_GetAllAsync_ShouldReturnAllPersistedEvents()
    {
        await using var context = CreateDbContext(nameof(Repository_GetAllAsync_ShouldReturnAllPersistedEvents));
        var repository = new Repository<Event>(context);

        await repository.AddAsync(new Event
        {
            Title = "Event One",
            Description = "First",
            Date = DateTime.UtcNow.AddDays(5),
            Venue = "Lab 1",
            OrganizerId = "org-1"
        });
        await repository.AddAsync(new Event
        {
            Title = "Event Two",
            Description = "Second",
            Date = DateTime.UtcNow.AddDays(8),
            Venue = "Lab 2",
            OrganizerId = "org-2"
        });

        var all = await repository.GetAllAsync();

        Assert.Equal(2, all.Count);
    }

    [Fact]
    public async Task Repository_UpdateAsync_ShouldModifyExistingEvent()
    {
        await using var context = CreateDbContext(nameof(Repository_UpdateAsync_ShouldModifyExistingEvent));
        var repository = new Repository<Event>(context);

        var ev = new Event
        {
            Title = "Robotics Expo",
            Description = "Initial description",
            Date = DateTime.UtcNow.AddDays(12),
            Venue = "Hall A",
            OrganizerId = "org-1",
            Status = EventStatus.Pending
        };
        await repository.AddAsync(ev);

        ev.Venue = "Hall B";
        ev.Status = EventStatus.Approved;
        await repository.UpdateAsync(ev);

        var updated = await repository.GetByIdAsync(ev.Id);
        Assert.NotNull(updated);
        Assert.Equal("Hall B", updated.Venue);
        Assert.Equal(EventStatus.Approved, updated.Status);
    }

    [Fact]
    public async Task Repository_DeleteAsync_ShouldRemoveEvent()
    {
        await using var context = CreateDbContext(nameof(Repository_DeleteAsync_ShouldRemoveEvent));
        var repository = new Repository<Event>(context);

        var ev = new Event
        {
            Title = "Temporary Event",
            Description = "To be deleted",
            Date = DateTime.UtcNow.AddDays(4),
            Venue = "Room 101",
            OrganizerId = "org-1"
        };
        await repository.AddAsync(ev);

        await repository.DeleteAsync(ev);

        var deleted = await repository.GetByIdAsync(ev.Id);
        Assert.Null(deleted);
    }

    [Fact]
    public async Task EventRepository_GetUpcomingApprovedAsync_ShouldFilterPendingPastAndRejected()
    {
        await using var context = CreateDbContext(nameof(EventRepository_GetUpcomingApprovedAsync_ShouldFilterPendingPastAndRejected));
        var eventRepo = new EventRepository(context);
        var now = DateTime.UtcNow;

        await eventRepo.AddAsync(new Event
        {
            Title = "Upcoming Approved",
            Description = "Visible",
            Date = now.AddDays(5),
            Venue = "Hall 1",
            OrganizerId = "org-1",
            Status = EventStatus.Approved
        });
        await eventRepo.AddAsync(new Event
        {
            Title = "Upcoming Pending",
            Description = "Hidden",
            Date = now.AddDays(6),
            Venue = "Hall 2",
            OrganizerId = "org-1",
            Status = EventStatus.Pending
        });
        await eventRepo.AddAsync(new Event
        {
            Title = "Past Approved",
            Description = "Expired",
            Date = now.AddDays(-2),
            Venue = "Hall 3",
            OrganizerId = "org-1",
            Status = EventStatus.Approved
        });

        var upcoming = await eventRepo.GetUpcomingApprovedAsync(now);

        Assert.Single(upcoming);
        Assert.Equal("Upcoming Approved", upcoming[0].Title);
    }

    [Fact]
    public async Task EventRegistrationRepository_ExistsAndHasRegistrations_ShouldReflectDatabaseState()
    {
        await using var context = CreateDbContext(nameof(EventRegistrationRepository_ExistsAndHasRegistrations_ShouldReflectDatabaseState));
        var regRepo = new EventRegistrationRepository(context);

        await regRepo.AddAsync(new EventRegistration
        {
            EventId = 10,
            StudentId = "student-1"
        });

        Assert.True(await regRepo.ExistsAsync(10, "student-1"));
        Assert.False(await regRepo.ExistsAsync(10, "student-2"));
        Assert.True(await regRepo.HasRegistrationsAsync(10));
        Assert.False(await regRepo.HasRegistrationsAsync(99));
    }
}

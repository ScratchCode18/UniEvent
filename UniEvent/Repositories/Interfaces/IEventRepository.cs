
using UniEvent.Models;

namespace UniEvent.Repositories.Interfaces;

public interface IEventRepository : IRepository<Event>
{
    Task<List<Event>> GetUpcomingApprovedAsync(DateTime currentDate);
    Task<List<Event>> GetByOrganizerAsync(string organizerId);
    Task<Event?> GetByIdForOrganizerAsync(int id, string organizerId);
    Task<List<Event>> GetPendingWithOrganizerAsync();
    Task<int> GetTotalCountAsync();
    Task<int> GetCountByStatusAsync(EventStatus status);
}

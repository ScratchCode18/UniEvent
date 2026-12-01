using Microsoft.Extensions.Caching.Memory;
using Microsoft.AspNetCore.Mvc;
using UniEvent.Models;
using UniEvent.Repositories.Interfaces;
using UniEvent.ViewModels;

namespace UniEvent.Controllers;

public class HomeController : Controller
{
    private readonly IEventRepository _eventRepository;
    private readonly IMemoryCache _cache;

    public HomeController(
    IEventRepository eventRepository,
    IMemoryCache cache)
    {
        _eventRepository = eventRepository;
        _cache = cache;
    }

    public async Task<IActionResult> Index()
    {
        var upcomingEvents =
            await GetCachedUpcomingEventsAsync();

        var viewModel = new HomeViewModel
        {
            UpcomingEvents = upcomingEvents,
            SelectedCategory = HttpContext.Session.GetString("SelectedCategory") ?? "all"
        };

        return View(viewModel);
    }

    [HttpGet]
    public async Task<IActionResult> SearchEvents(string? searchTerm)
    {
        var events = await GetCachedUpcomingEventsAsync();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            searchTerm = searchTerm.Trim();

            events = events.Where(e =>
                e.Title.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                (e.Category != null &&
                 e.Category.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)) ||
                e.Description.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)
            ).ToList();
        }

        return PartialView("_EventCards", events);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult SaveCategory(string category)
    {
        HttpContext.Session.SetString("SelectedCategory", category);
        return Ok();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(
        Duration = 0,
        Location = ResponseCacheLocation.None,
        NoStore = true)]
    public IActionResult Error()
    {
        return View();
    }
    private async Task<List<Event>> GetCachedUpcomingEventsAsync()
    {
        return await _cache.GetOrCreateAsync(
            "UpcomingApprovedEvents",
            async entry =>
            {
                entry.AbsoluteExpirationRelativeToNow =
                    TimeSpan.FromMinutes(5);

                return await _eventRepository
                    .GetUpcomingApprovedAsync(DateTime.Now);
            }) ?? new List<Event>();
    }
}

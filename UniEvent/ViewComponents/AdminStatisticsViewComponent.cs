
using Microsoft.AspNetCore.Mvc;
using UniEvent.Models;
using UniEvent.Repositories.Interfaces;
using UniEvent.ViewModels;

namespace UniEvent.ViewComponents;

public class AdminStatisticsViewComponent : ViewComponent
{
    private readonly IEventRepository _eventRepository;
    private readonly IUserRepository _userRepository;

    public AdminStatisticsViewComponent(
        IEventRepository eventRepository,
        IUserRepository userRepository)
    {
        _eventRepository = eventRepository;
        _userRepository = userRepository;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var model = new AdminDashboardViewModel
        {
            TotalUsers = await _userRepository.GetTotalCountAsync(),

            TotalEvents = await _eventRepository.GetTotalCountAsync(),

            PendingEvents = await _eventRepository
                .GetCountByStatusAsync(EventStatus.Pending),

            ApprovedEvents = await _eventRepository
                .GetCountByStatusAsync(EventStatus.Approved),

            RejectedEvents = await _eventRepository
                .GetCountByStatusAsync(EventStatus.Rejected)
        };

        return View(model);
    }
}

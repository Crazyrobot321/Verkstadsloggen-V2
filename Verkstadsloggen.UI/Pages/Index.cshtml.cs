using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Verkstadsloggen.Application;
using Verkstadsloggen.Application.Interface.Service;
using Verkstadsloggen.Domain.Enum;
using Verkstadsloggen.Domain.Models;
using Verkstadsloggen.Infrastructure.Identity;

namespace Verkstadsloggen.UI.Pages;

[Authorize]
public class DashboardModel : PageModel
{
    private readonly IJobService _jobService;
    private readonly IMechanicService _mechanicService;

    private readonly ICurrentUserService _currentUserService;

    public DashboardModel(IJobService jobService, IMechanicService mechanicService, ICurrentUserService currentUserService)
    {
        _jobService = jobService;
        _mechanicService = mechanicService;
        _currentUserService = currentUserService;
    }

    public List<Job> Jobs { get; set; } = new();
    public List<Job> Latest { get; set; } = new();
    public List<MechanicWorkload> Loads { get; set; } = new();
    public int NotStarted { get; set; }
    public int InProgress { get; set; }
    public int Completed { get; set; }

    public async Task OnGetAsync()
    {
        var currentUser = await _currentUserService.GetCurrentUserAsync(User);

        Jobs = await _jobService.GetJobsForUserAsync(currentUser.isAdmin, currentUser.isMechanic, currentUser?.personId);

        NotStarted = Jobs.Count(j => j.Status == JobStatus.NotStarted);
        InProgress = Jobs.Count(j => j.Status == JobStatus.InProgress);
        Completed = Jobs.Count(j => j.Status == JobStatus.Completed);

        Latest = Jobs.OrderByDescending(j => j.CreatedAt).Take(5).ToList();

        var workload = await _mechanicService.GetMechanicWorkloadAsync();
        Loads = currentUser.isAdmin
            ? workload
            : workload.Where(w => w.MechanicId == currentUser?.personId).ToList();
    }
}
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using Verkstadsloggen.Domain.Models;
using Microsoft.AspNetCore.Authorization;
using Verkstadsloggen.Application.Interface.Service;
using Verkstadsloggen.Domain.Enum;

namespace Verkstadsloggen.UI.Pages
{
    [Authorize]
    public class JobsModel : PageModel
    {
        private readonly ICurrentUserService _currentUserService;
        private readonly IJobService _jobService;
        private readonly IMechanicService _mechanicService;
        private readonly IPersonService _personService;

        public JobsModel(IJobService jobService, IMechanicService mechanicService, IPersonService personService, ICurrentUserService currentUserService)
        {
            _jobService = jobService;
            _mechanicService = mechanicService;
            _personService = personService;
            _currentUserService = currentUserService;
        }

        public List<Job> jobs { get; set; } = new();
        public List<Mechanic> mechanics { get; set; } = new();
        public List<Customer> customers { get; set; } = new();

        [BindProperty]
        [Required]
        public string Title { get; set; } = string.Empty;

        [BindProperty]
        [Required]
        public string Description { get; set; } = string.Empty;

        [BindProperty]
        public Guid? MechanicId { get; set; }
        [BindProperty]
        public Guid? CustomerId { get; set; }
        [BindProperty]
        public string LicensePlate { get; set; } = string.Empty;

        public async Task OnGetAsync(string search)
        {
            await LoadAsync();

            if (User.IsInRole("Admin") && MechanicId == null)
            {
                MechanicId = (await _mechanicService.GetLeastBusyMechanicAsync())?.Id;
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                jobs = jobs
                    .Where(j => j.LicensePlate != null &&
                                j.LicensePlate.Contains(search, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!User.IsInRole("Admin"))
            {
                return Forbid();
            }

            if (!ModelState.IsValid)
            {
                await LoadAsync();
                return Page();
            }

            var job = new Job
            {
                Title = Title,
                Description = Description,
                Status = JobStatus.NotStarted,
                CustomerId = CustomerId,
                MechanicId = MechanicId,
                LicensePlate = LicensePlate,
            };

            await _jobService.CreateJobAsync(job);
            return RedirectToPage();
        }

        private async Task LoadAsync()
        {
            var currentUser = await _currentUserService.GetCurrentUserAsync(User);

            jobs = await _jobService.GetJobsForUserAsync(currentUser.IsAdmin, currentUser.IsMechanic, currentUser.PersonId);

            mechanics = await _mechanicService.GetAllMechanicsAsync();
            customers = await _personService.GetAllCustomersAsync();
        }
    }
}
using Abp.Application.Services.Dto;

namespace HealthcareManagement.Patients.Dto
{
    public class PagedPatientRequestDto : PagedAndSortedResultRequestDto
    {
        public string Filter { get; set; }
    }
}

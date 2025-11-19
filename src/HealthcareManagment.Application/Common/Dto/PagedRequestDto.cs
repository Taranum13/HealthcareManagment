using Abp.Application.Services.Dto;

namespace HealthcareManagment.Common.Dto
{
    public class PagedRequestDto : PagedAndSortedResultRequestDto
    {
        public string Keyword { get; set; }
    }
}

using Abp.Application.Services;
using Abp.Application.Services.Dto;
using HealthcareManagment.Beds.Dto;
using HealthcareManagment.Common.Dto;
using System.Threading.Tasks;

namespace HealthcareManagment.Beds
{
    public interface IBedAppService : IApplicationService
    {
        Task<PagedResultDto<BedDto>> GetAllAsync(PagedRequestDto input);
        Task<BedDto> GetAsync(EntityDto<int> input);
        Task<BedDto> CreateAsync(CreateBedDto input);
        Task<BedDto> UpdateAsync(UpdateBedDto input);
        Task DeleteAsync(EntityDto<int> input);
    }
}

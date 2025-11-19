using Abp.Application.Services;
using Abp.Application.Services.Dto;
using HealthcareManagment.Common.Dto;
using HealthcareManagment.Doctors.Dto;
using System.Threading.Tasks;

namespace HealthcareManagment.Doctors
{
    public interface IDoctorAppService : IApplicationService
    {
        Task<DoctorDto> GetAsync(EntityDto<int> input);
        Task<PagedResultDto<DoctorDto>> GetAllAsync(PagedRequestDto input);
        Task<DoctorDto> CreateAsync(CreateDoctorDto input);
        Task<DoctorDto> UpdateAsync(UpdateDoctorDto input);
        Task DeleteAsync(EntityDto<int> input);
    }
}

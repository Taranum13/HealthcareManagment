using Abp.Application.Services;
using Abp.Application.Services.Dto;
using HealthcareManagement.Patients.Dto;
using System.Threading.Tasks;

namespace HealthcareManagement.Patients
{
    public interface IPatientAppService : IApplicationService
    {
        Task<PagedResultDto<PatientListDto>> GetAllAsync(string keyword, string sorting, int skipCount, int maxResultCount);

        Task<PatientListDto> GetAsync(EntityDto<int> input);
        Task<PatientListDto> CreateAsync(CreatePatientDto input);
        Task<PatientListDto> UpdateAsync(UpdatePatientDto input);
        Task DeleteAsync(EntityDto<int> input);
    }
}

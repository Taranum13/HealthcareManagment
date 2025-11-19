using Abp.Application.Services;
using HealthcareManagment.Sessions.Dto;
using System.Threading.Tasks;

namespace HealthcareManagment.Sessions;

public interface ISessionAppService : IApplicationService
{
    Task<GetCurrentLoginInformationsOutput> GetCurrentLoginInformations();
}

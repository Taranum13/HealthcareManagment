using Abp.Application.Services;
using HealthcareManagment.Authorization.Accounts.Dto;
using System.Threading.Tasks;

namespace HealthcareManagment.Authorization.Accounts;

public interface IAccountAppService : IApplicationService
{
    Task<IsTenantAvailableOutput> IsTenantAvailable(IsTenantAvailableInput input);

    Task<RegisterOutput> Register(RegisterInput input);
}

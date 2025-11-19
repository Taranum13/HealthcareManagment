using Abp.Application.Services;
using HealthcareManagment.MultiTenancy.Dto;

namespace HealthcareManagment.MultiTenancy;

public interface ITenantAppService : IAsyncCrudAppService<TenantDto, int, PagedTenantResultRequestDto, CreateTenantDto, TenantDto>
{
}


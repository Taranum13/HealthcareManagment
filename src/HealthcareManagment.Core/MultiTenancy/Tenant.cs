using Abp.MultiTenancy;
using HealthcareManagment.Authorization.Users;

namespace HealthcareManagment.MultiTenancy;

public class Tenant : AbpTenant<User>
{
    public Tenant()
    {
    }

    public Tenant(string tenancyName, string name)
        : base(tenancyName, name)
    {
    }
}

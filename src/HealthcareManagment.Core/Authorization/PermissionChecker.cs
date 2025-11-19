using Abp.Authorization;
using HealthcareManagment.Authorization.Roles;
using HealthcareManagment.Authorization.Users;

namespace HealthcareManagment.Authorization;

public class PermissionChecker : PermissionChecker<Role, User>
{
    public PermissionChecker(UserManager userManager)
        : base(userManager)
    {
    }
}

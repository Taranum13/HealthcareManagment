using Abp.Authorization;
using Abp.Localization;
using Abp.MultiTenancy;

namespace HealthcareManagment.Authorization;

public class HealthcareManagmentAuthorizationProvider : AuthorizationProvider
{
    public override void SetPermissions(IPermissionDefinitionContext context)
    {
        context.CreatePermission(PermissionNames.Pages_Users, L("Users"));
        context.CreatePermission(PermissionNames.Pages_Patients, L("Patients"));
        context.CreatePermission(PermissionNames.Pages_Doctors, L("Doctors"));
        context.CreatePermission(PermissionNames.Pages_Rooms, L("Rooms"));
        context.CreatePermission(PermissionNames.Pages_Beds, L("Beds"));

        context.CreatePermission(PermissionNames.Pages_Users_Activation, L("UsersActivation"));
        context.CreatePermission(PermissionNames.Pages_Roles, L("Roles"));
        context.CreatePermission(PermissionNames.Pages_Tenants, L("Tenants"), multiTenancySides: MultiTenancySides.Host);
    }

    private static ILocalizableString L(string name)
    {
        return new LocalizableString(name, HealthcareManagmentConsts.LocalizationSourceName);
    }
}

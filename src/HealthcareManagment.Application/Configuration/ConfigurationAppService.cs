using Abp.Authorization;
using Abp.Runtime.Session;
using HealthcareManagment.Configuration.Dto;
using System.Threading.Tasks;

namespace HealthcareManagment.Configuration;

[AbpAuthorize]
public class ConfigurationAppService : HealthcareManagmentAppServiceBase, IConfigurationAppService
{
    public async Task ChangeUiTheme(ChangeUiThemeInput input)
    {
        await SettingManager.ChangeSettingForUserAsync(AbpSession.ToUserIdentifier(), AppSettingNames.UiTheme, input.Theme);
    }
}

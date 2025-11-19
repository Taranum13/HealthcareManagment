using HealthcareManagment.Configuration.Dto;
using System.Threading.Tasks;

namespace HealthcareManagment.Configuration;

public interface IConfigurationAppService
{
    Task ChangeUiTheme(ChangeUiThemeInput input);
}

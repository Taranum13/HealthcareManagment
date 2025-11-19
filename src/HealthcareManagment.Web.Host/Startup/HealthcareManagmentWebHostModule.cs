using Abp.Modules;
using Abp.Reflection.Extensions;
using HealthcareManagment.Configuration;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;

namespace HealthcareManagment.Web.Host.Startup
{
    [DependsOn(
       typeof(HealthcareManagmentWebCoreModule))]
    public class HealthcareManagmentWebHostModule : AbpModule
    {
        private readonly IWebHostEnvironment _env;
        private readonly IConfigurationRoot _appConfiguration;

        public HealthcareManagmentWebHostModule(IWebHostEnvironment env)
        {
            _env = env;
            _appConfiguration = env.GetAppConfiguration();
        }

        public override void Initialize()
        {
            IocManager.RegisterAssemblyByConvention(typeof(HealthcareManagmentWebHostModule).GetAssembly());
        }
    }
}

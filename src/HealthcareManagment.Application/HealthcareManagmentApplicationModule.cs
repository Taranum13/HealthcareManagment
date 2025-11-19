using Abp.AutoMapper;
using Abp.Modules;
using Abp.Reflection.Extensions;
using HealthcareManagment.Authorization;

namespace HealthcareManagment;

[DependsOn(
    typeof(HealthcareManagmentCoreModule),
    typeof(AbpAutoMapperModule))]
public class HealthcareManagmentApplicationModule : AbpModule
{
    public override void PreInitialize()
    {
        Configuration.Authorization.Providers.Add<HealthcareManagmentAuthorizationProvider>();
    }

    public override void Initialize()
    {
        var thisAssembly = typeof(HealthcareManagmentApplicationModule).GetAssembly();

        IocManager.RegisterAssemblyByConvention(thisAssembly);

        Configuration.Modules.AbpAutoMapper().Configurators.Add(
            // Scan the assembly for classes which inherit from AutoMapper.Profile
            cfg => cfg.AddMaps(thisAssembly)
        );
    }
}

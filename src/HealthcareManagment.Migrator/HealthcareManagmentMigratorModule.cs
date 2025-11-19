using Abp.Events.Bus;
using Abp.Modules;
using Abp.Reflection.Extensions;
using HealthcareManagment.Configuration;
using HealthcareManagment.EntityFrameworkCore;
using HealthcareManagment.Migrator.DependencyInjection;
using Castle.MicroKernel.Registration;
using Microsoft.Extensions.Configuration;

namespace HealthcareManagment.Migrator;

[DependsOn(typeof(HealthcareManagmentEntityFrameworkModule))]
public class HealthcareManagmentMigratorModule : AbpModule
{
    private readonly IConfigurationRoot _appConfiguration;

    public HealthcareManagmentMigratorModule(HealthcareManagmentEntityFrameworkModule abpProjectNameEntityFrameworkModule)
    {
        abpProjectNameEntityFrameworkModule.SkipDbSeed = true;

        _appConfiguration = AppConfigurations.Get(
            typeof(HealthcareManagmentMigratorModule).GetAssembly().GetDirectoryPathOrNull()
        );
    }

    public override void PreInitialize()
    {
        Configuration.DefaultNameOrConnectionString = _appConfiguration.GetConnectionString(
            HealthcareManagmentConsts.ConnectionStringName
        );

        Configuration.BackgroundJobs.IsJobExecutionEnabled = false;
        Configuration.ReplaceService(
            typeof(IEventBus),
            () => IocManager.IocContainer.Register(
                Component.For<IEventBus>().Instance(NullEventBus.Instance)
            )
        );
    }

    public override void Initialize()
    {
        IocManager.RegisterAssemblyByConvention(typeof(HealthcareManagmentMigratorModule).GetAssembly());
        ServiceCollectionRegistrar.Register(IocManager);
    }
}

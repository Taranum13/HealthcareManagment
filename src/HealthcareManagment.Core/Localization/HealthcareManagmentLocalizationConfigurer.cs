using Abp.Configuration.Startup;
using Abp.Localization.Dictionaries;
using Abp.Localization.Dictionaries.Xml;
using Abp.Reflection.Extensions;

namespace HealthcareManagment.Localization;

public static class HealthcareManagmentLocalizationConfigurer
{
    public static void Configure(ILocalizationConfiguration localizationConfiguration)
    {
        localizationConfiguration.Sources.Add(
            new DictionaryBasedLocalizationSource(HealthcareManagmentConsts.LocalizationSourceName,
                new XmlEmbeddedFileLocalizationDictionaryProvider(
                    typeof(HealthcareManagmentLocalizationConfigurer).GetAssembly(),
                    "HealthcareManagment.Localization.SourceFiles"
                )
            )
        );
    }
}

using HealthcareManagment.Debugging;

namespace HealthcareManagment;

public class HealthcareManagmentConsts
{
    public const string LocalizationSourceName = "HealthcareManagment";

    public const string ConnectionStringName = "Default";

    public const bool MultiTenancyEnabled = true;


    /// <summary>
    /// Default pass phrase for SimpleStringCipher decrypt/encrypt operations
    /// </summary>
    public static readonly string DefaultPassPhrase =
        DebugHelper.IsDebug ? "gsKxGZ012HLL3MI5" : "4fda5345c0fa4316a641c7958e295b4e";
}

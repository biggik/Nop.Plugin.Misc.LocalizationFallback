using nopLocalizationHelper;

namespace Nop.Plugin.Misc.LocalizationFallback.Resources;

internal static class Cultures
{
    public const string EN = "en-US";
    public const string IS = "is-IS";
}

[LocaleStringProvider]
public static class ConfigurationResources
{
    [LocaleString(Cultures.EN, "Fallback language", "Language to use when a resource string is missing for the UI language")]
    [LocaleString(Cultures.IS, "Varatungumál", "Tungumál sem nota skal þegar texta vantar fyrir tungumál viðmóts")]
    public const string FallbackLanguage = "Status.LocalizationFallback.Configuration.FallbackLanguage";
}

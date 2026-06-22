using Nop.Core.Configuration;

namespace Nop.Plugin.Misc.LocalizationFallback;

public class LocalizationFallbackSettings : ISettings
{
    /// <summary>
    /// Language identifier to use when a resource is missing for the requested language.
    /// Zero disables fallback.
    /// </summary>
    public int FallbackLanguageId { get; set; }
}

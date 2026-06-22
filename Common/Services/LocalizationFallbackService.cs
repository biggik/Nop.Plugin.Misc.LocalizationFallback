using Nop.Core;
using Nop.Core.Domain.Localization;
using Nop.Services.Configuration;
using Nop.Services.Localization;
using Nop.Services.Logging;

namespace Nop.Plugin.Misc.LocalizationFallback.Services;

/// <summary>
/// Extends the core localization service with a configurable fallback language for missing resources.
/// </summary>
public class LocalizationFallbackService : LocalizationService
{
    private readonly IStoreContext _storeContext;

    public LocalizationFallbackService(
        ILanguageService languageService,
        ILocalizedEntityService localizedEntityService,
        ILogger logger,
        Nop.Data.IRepository<LocaleStringResource> lsrRepository,
        ISettingService settingService,
        Nop.Core.Caching.IStaticCacheManager staticCacheManager,
        IWorkContext workContext,
        LocalizationSettings localizationSettings,
        IStoreContext storeContext)
        : base(languageService, localizedEntityService, logger, lsrRepository, settingService, staticCacheManager, workContext, localizationSettings)
    {
        _storeContext = storeContext;
    }

    public override async Task<LocaleStringResource> GetLocaleStringResourceByNameAsync(string resourceName, int languageId,
        bool logIfNotFound = true)
    {
        var resource = await base.GetLocaleStringResourceByNameAsync(resourceName, languageId, false);
        if (resource != null)
            return resource;

        var fallbackLanguageId = await GetFallbackLanguageIdAsync();
        if (fallbackLanguageId > 0 && fallbackLanguageId != languageId)
        {
            resource = await base.GetLocaleStringResourceByNameAsync(resourceName, fallbackLanguageId, false);
            if (resource != null)
                return resource;
        }

        if (logIfNotFound)
            await _logger.WarningAsync($"Resource string ({resourceName}) not found. Language ID = {languageId}");

        return null;
    }

    public override LocaleStringResource GetLocaleStringResourceByName(string resourceName, int languageId,
        bool logIfNotFound = true)
    {
        var resource = base.GetLocaleStringResourceByName(resourceName, languageId, false);
        if (resource != null)
            return resource;

        var fallbackLanguageId = GetFallbackLanguageId();
        if (fallbackLanguageId > 0 && fallbackLanguageId != languageId)
        {
            resource = base.GetLocaleStringResourceByName(resourceName, fallbackLanguageId, false);
            if (resource != null)
                return resource;
        }

        if (logIfNotFound)
            _logger.Warning($"Resource string ({resourceName}) not found. Language ID = {languageId}");

        return null;
    }

    public override async Task<string> GetResourceAsync(string resourceKey, int languageId,
        bool logIfNotFound = true, string defaultValue = "", bool returnEmptyIfNotFound = false)
    {
        var result = await base.GetResourceAsync(resourceKey, languageId, false, defaultValue, returnEmptyIfNotFound: true);
        if (!string.IsNullOrEmpty(result))
            return result;

        var fallbackLanguageId = await GetFallbackLanguageIdAsync();
        if (fallbackLanguageId > 0 && fallbackLanguageId != languageId)
        {
            result = await base.GetResourceAsync(resourceKey, fallbackLanguageId, false, defaultValue, returnEmptyIfNotFound: true);
            if (!string.IsNullOrEmpty(result))
                return result;
        }

        return await base.GetResourceAsync(resourceKey, languageId, logIfNotFound, defaultValue, returnEmptyIfNotFound);
    }

    private async Task<int> GetFallbackLanguageIdAsync()
    {
        var storeScope = await _storeContext.GetActiveStoreScopeConfigurationAsync();
        var settings = await _settingService.LoadSettingAsync<LocalizationFallbackSettings>(storeScope);

        return settings.FallbackLanguageId;
    }

    private int GetFallbackLanguageId()
    {
        var storeScope = _storeContext.GetActiveStoreScopeConfigurationAsync().GetAwaiter().GetResult();
        var settings = _settingService.LoadSettingAsync<LocalizationFallbackSettings>(storeScope).GetAwaiter().GetResult();

        return settings.FallbackLanguageId;
    }
}

using Nop.Core;
using Nop.Core.Domain.Localization;
using Nop.Plugin.Misc.LocalizationFallback.Controllers;
using Nop.Services.Common;
using Nop.Services.Configuration;
using Nop.Services.Localization;
using Nop.Services.Plugins;
using nopLocalizationHelper;

namespace Nop.Plugin.Misc.LocalizationFallback;

public class LocalizationFallbackPlugin : BasePlugin, IMiscPlugin
{
    private readonly ISettingService _settingService;
    private readonly IWebHelper _webHelper;
    private readonly ILocalizationService _localizationService;
    private readonly ILanguageService _languageService;

    public LocalizationFallbackPlugin(
        ISettingService settingService,
        IWebHelper webHelper,
        ILocalizationService localizationService,
        ILanguageService languageService)
    {
        _settingService = settingService;
        _webHelper = webHelper;
        _localizationService = localizationService;
        _languageService = languageService;
    }

    public override string GetConfigurationPageUrl()
        => $"{_webHelper.GetStoreLocation()}Admin/{LocalizationFallbackController.ControllerName}/Configure";

    private async Task<LocaleStringHelper<LocaleStringResource>> CreateResourceHelperAsync()
    {
        return new LocaleStringHelper<LocaleStringResource>
        (
            pluginAssembly: GetType().Assembly,
            languageCultures: from lang in await _languageService.GetAllLanguagesAsync() select (lang.Id, lang.LanguageCulture),
            getResource: (resourceName, languageId) => _localizationService.GetLocaleStringResourceByNameAsync(resourceName, languageId, false),
            createResource: (languageId, resourceName, resourceValue) => new LocaleStringResource { LanguageId = languageId, ResourceName = resourceName, ResourceValue = resourceValue },
            insertResource: _localizationService.InsertLocaleStringResourceAsync,
            updateResource: (lsr, resourceValue) => { lsr.ResourceValue = resourceValue; return _localizationService.UpdateLocaleStringResourceAsync(lsr); },
            deleteResource: _localizationService.DeleteLocaleStringResourceAsync,
            areResourcesEqual: (lsr, resourceValue) => lsr.ResourceValue == resourceValue
        );
    }

    private async Task InstallLocaleResourcesAsync()
    {
        await (await CreateResourceHelperAsync()).CreateLocaleStringsAsync();
    }

    public override async Task InstallAsync()
    {
        await _settingService.SaveSettingAsync(new LocalizationFallbackSettings());
        await InstallLocaleResourcesAsync();
        await base.InstallAsync();
    }

    public override async Task UpdateAsync(string currentVersion, string targetVersion)
    {
        await InstallLocaleResourcesAsync();
        await base.UpdateAsync(currentVersion, targetVersion);
    }

    public override async Task UninstallAsync()
    {
        await _settingService.DeleteSettingAsync<LocalizationFallbackSettings>();
        await (await CreateResourceHelperAsync()).DeleteLocaleStringsAsync();
        await base.UninstallAsync();
    }
}

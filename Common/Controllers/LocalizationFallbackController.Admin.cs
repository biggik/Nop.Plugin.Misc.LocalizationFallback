using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Nop.Plugin.Misc.LocalizationFallback.Models;
using Nop.Web.Framework;
using Nop.Web.Framework.Mvc.Filters;

namespace Nop.Plugin.Misc.LocalizationFallback.Controllers;

public partial class LocalizationFallbackController
{
    [AuthorizeAdmin]
    [Area(AreaNames.ADMIN)]
    public async Task<IActionResult> ConfigureAsync()
    {
        var storeScope = await _storeContext.GetActiveStoreScopeConfigurationAsync();
        var settings = await _settingService.LoadSettingAsync<LocalizationFallbackSettings>(storeScope);

        var model = new ConfigurationModel
        {
            FallbackLanguageId = settings.FallbackLanguageId,
            AvailableLanguages = await GetAvailableLanguagesAsync(settings.FallbackLanguageId)
        };

        return View($"{ViewRoute}Configure.cshtml", model);
    }

    [HttpPost]
    [AuthorizeAdmin]
    [AutoValidateAntiforgeryToken]
    [Area(AreaNames.ADMIN)]
    public async Task<IActionResult> ConfigureAsync(ConfigurationModel model)
    {
        if (!ModelState.IsValid)
            return await ConfigureAsync();

        var storeScope = await _storeContext.GetActiveStoreScopeConfigurationAsync();
        var settings = await _settingService.LoadSettingAsync<LocalizationFallbackSettings>(storeScope);

        settings.FallbackLanguageId = model.FallbackLanguageId;

        await _settingService.SaveSettingAsync(settings, storeScope);
        await _settingService.ClearCacheAsync();

        _notificationService.SuccessNotification(await _localizationService.GetResourceAsync("Admin.Plugins.Saved"));

        return await ConfigureAsync();
    }

    private async Task<IList<SelectListItem>> GetAvailableLanguagesAsync(int selectedLanguageId)
    {
        var languages = await _languageService.GetAllLanguagesAsync(showHidden: true);

        var items = new List<SelectListItem>
        {
            new()
            {
                Text = await _localizationService.GetResourceAsync("Admin.Common.None"),
                Value = "0",
                Selected = selectedLanguageId == 0
            }
        };

        items.AddRange(languages.Select(language => new SelectListItem
        {
            Text = language.Name,
            Value = language.Id.ToString(),
            Selected = language.Id == selectedLanguageId
        }));

        return items;
    }
}

using Microsoft.AspNetCore.Mvc.Rendering;
using Nop.Plugin.Misc.LocalizationFallback.Resources;
using Nop.Web.Framework.Models;
using Nop.Web.Framework.Mvc.ModelBinding;

namespace Nop.Plugin.Misc.LocalizationFallback.Models;

public partial record ConfigurationModel : BaseNopModel
{
    [NopResourceDisplayName(ConfigurationResources.FallbackLanguage)]
    public int FallbackLanguageId { get; set; }

    public IList<SelectListItem> AvailableLanguages { get; set; } = [];
}

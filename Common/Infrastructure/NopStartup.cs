using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Nop.Core.Infrastructure;
using Nop.Plugin.Misc.LocalizationFallback.Services;
using Nop.Services.Localization;

namespace Nop.Plugin.Misc.LocalizationFallback.Infrastructure;

public class NopStartup : INopStartup
{
    public void ConfigureServices(IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<ILocalizationService, LocalizationFallbackService>();
    }

    public void Configure(IApplicationBuilder application)
    {
    }

    public int Order => 16384;
}

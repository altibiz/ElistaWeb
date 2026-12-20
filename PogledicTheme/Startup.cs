using Microsoft.Extensions.DependencyInjection;
using OrchardCore.Modules;
using PogledicTheme.AutosyncRecipes;

namespace PogledicTheme;

public class Startup : StartupBase
{
    public override void ConfigureServices(IServiceCollection services)
    {
        services.AddScoped<IModularTenantEvents, AutosyncRecipesTenantEvents>();
    }
}

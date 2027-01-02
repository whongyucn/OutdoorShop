using System;
using Ridgeline.Web.Interfaces;
using Ridgeline.Web.Services;

namespace Ridgeline.Web;

public static class DependencyInjection
{
    public static IServiceCollection AddWebServices(this IServiceCollection services)
    {
        services.AddScoped<IHomePageService, HomePageService>();
        return services;
    }
}

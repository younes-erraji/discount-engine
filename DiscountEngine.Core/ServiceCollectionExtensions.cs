using DiscountEngine.Core.Interfaces;
using DiscountEngine.Core.Services;
using Microsoft.Extensions.DependencyInjection;

namespace DiscountEngine.Core;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddDiscountEngine(this IServiceCollection services)
    {
        services.AddScoped<IDiscountService, DiscountService>();
        return services;
    }
}

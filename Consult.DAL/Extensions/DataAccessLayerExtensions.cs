using Consult.BO.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Consult.DAL.Extensions;

public static class DataAccessLayerServiceExtensions
{
    public static IServiceCollection AddDataAccessLayerServices(this IServiceCollection services)
    {
        // Add Entity Framework
        services.AddDbContext<AutomotiveConsultContext>(options =>
            options.UseSqlServer(services.BuildServiceProvider()
                .GetRequiredService<IConfiguration>()
                .GetConnectionString("AutomotiveConsultConnectionString")));

        // Register Data Access Layer services
        services.AddScoped<ICar, CarDAL>();
        services.AddScoped<IDealer, DealerDAL>();
        services.AddScoped<IDealerCar, DealerCarDAL>();
        services.AddScoped<IGuest, GuestDAL>();
        services.AddScoped<IConsultHistory, ConsultHistoryDAL>();
        services.AddScoped<ISalesPerson, SalesPersonDAL>();

        return services;
    }
}
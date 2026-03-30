using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ByTheNumbers.Domain.Interfaces.Repositories;
using ByTheNumbers.Persistence.Data;
using ByTheNumbers.Persistence.Entities;
using ByTheNumbers.Persistence.Repositories;

namespace ByTheNumbers.Persistence.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddPersistence(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("ByTheNumbersDb")
            ?? "Host=localhost;Port=5432;Database=bythenumbers;Username=bythenumbers;Password=bythenumbers";

        services.AddDbContext<ByTheNumbersDbContext>(options =>
            options.UseNpgsql(connectionString));

        // Identity - use AddIdentityCore to avoid overriding JWT as the default auth scheme
        services.AddIdentityCore<ApplicationUser>(options =>
        {
            options.Password.RequireDigit = true;
            options.Password.RequireLowercase = true;
            options.Password.RequireUppercase = true;
            options.Password.RequireNonAlphanumeric = false;
            options.Password.RequiredLength = 8;
            options.User.RequireUniqueEmail = true;
            options.SignIn.RequireConfirmedEmail = false;
        })
        .AddRoles<IdentityRole>()
        .AddEntityFrameworkStores<ByTheNumbersDbContext>()
        .AddDefaultTokenProviders();

        // Repositories
        services.AddScoped<IBettingPickRepository, DbBettingPickRepository>();
        services.AddScoped<ISportEventRepository, DbSportEventRepository>();

        return services;
    }
}

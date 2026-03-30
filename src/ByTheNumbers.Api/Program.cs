using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using ByTheNumbers.Domain.Interfaces.Repositories;
using ByTheNumbers.Domain.Interfaces.Services;
using ByTheNumbers.DataAccess.Clients;
using ByTheNumbers.Business.Services;
using ByTheNumbers.Infrastructure.Caching;
using ByTheNumbers.Infrastructure.Configuration;
using ByTheNumbers.Infrastructure.Extensions;
using ByTheNumbers.Persistence.Extensions;
using ByTheNumbers.Persistence.Data;

var builder = WebApplication.CreateBuilder(args);

// ---------------------------------------------------------------------------
// Presentation Layer - API services
// ---------------------------------------------------------------------------
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "ByTheNumbers Betting Advisory API",
        Version = "v1",
        Description = "N-Layer sports betting advisory API with JWT auth, Kafka, Redis, and PostgreSQL."
    });

    // Add JWT auth to Swagger UI
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter your JWT token"
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });

    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
    {
        options.IncludeXmlComments(xmlPath);
    }
});

// CORS
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins("http://localhost:3000", "http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// ---------------------------------------------------------------------------
// Authentication - JWT Bearer
// ---------------------------------------------------------------------------
builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection(JwtSettings.SectionName));

var jwtSettings = builder.Configuration.GetSection(JwtSettings.SectionName).Get<JwtSettings>()!;
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidIssuer = jwtSettings.Issuer,
        ValidateAudience = true,
        ValidAudience = jwtSettings.Audience,
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.Secret)),
        ValidateLifetime = true,
        ClockSkew = TimeSpan.FromMinutes(1)
    };
});

builder.Services.AddAuthorization();

// ---------------------------------------------------------------------------
// Infrastructure Layer - Redis caching
// ---------------------------------------------------------------------------
builder.Services.AddRedisCache(builder.Configuration);

// ---------------------------------------------------------------------------
// Data Access Layer - Repositories (external API clients)
// ---------------------------------------------------------------------------
builder.Services.AddHttpClient<OddsApiClient>();
builder.Services.AddHttpClient<StatsApiClient>();

builder.Services.AddScoped<IOddsRepository>(provider =>
{
    var cacheService = provider.GetRequiredService<ICacheService>();
    var redisSettings = provider.GetRequiredService<Microsoft.Extensions.Options.IOptions<RedisSettings>>();
    var oddsLogger = provider.GetRequiredService<ILogger<CachedOddsRepository>>();
    var inner = provider.GetRequiredService<OddsApiClient>();

    return new CachedOddsRepository(inner, cacheService, redisSettings, oddsLogger);
});

builder.Services.AddScoped<IStatsRepository>(provider =>
{
    var cacheService = provider.GetRequiredService<ICacheService>();
    var redisSettings = provider.GetRequiredService<Microsoft.Extensions.Options.IOptions<RedisSettings>>();
    var statsLogger = provider.GetRequiredService<ILogger<CachedStatsRepository>>();
    var inner = provider.GetRequiredService<StatsApiClient>();

    return new CachedStatsRepository(inner, cacheService, redisSettings, statsLogger);
});

// ---------------------------------------------------------------------------
// Persistence Layer - PostgreSQL database + Identity
// ---------------------------------------------------------------------------
builder.Services.AddPersistence(builder.Configuration);

// ---------------------------------------------------------------------------
// Business Logic Layer - Services
// ---------------------------------------------------------------------------
builder.Services.AddScoped<IScoringService, ScoringService>();
builder.Services.AddScoped<IPicksService, PicksService>();
builder.Services.AddScoped<IAuthService, AuthService>();

// ---------------------------------------------------------------------------
// Infrastructure Layer - Kafka messaging
// ---------------------------------------------------------------------------
builder.Services.AddKafkaInfrastructure(builder.Configuration);

// ---------------------------------------------------------------------------
// App pipeline
// ---------------------------------------------------------------------------
var app = builder.Build();

// Auto-apply migrations in development
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();

    using var scope = app.Services.CreateScope();
    try
    {
        var db = scope.ServiceProvider.GetRequiredService<ByTheNumbersDbContext>();
        db.Database.Migrate();
        app.Logger.LogInformation("Database migrations applied successfully");
    }
    catch (Exception ex)
    {
        app.Logger.LogWarning(ex, "Database migration failed - app will continue without database. Run PostgreSQL to enable persistence.");
    }
}

app.UseHttpsRedirection();
app.UseCors();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();

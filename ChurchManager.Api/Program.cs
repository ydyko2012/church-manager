using System.Text;
using System.Text.Json.Serialization;
using ChurchManager.Api.Authorization;
using ChurchManager.Api.Data;
using ChurchManager.Api.Models.Auth;
using ChurchManager.Api.Services.Auth;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
        options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
    });

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Church Manager API",
        Version = "v1",
        Description = "API de gestion d'église — Membres, Événements, Authentification, Paramètres",
        Contact = new OpenApiContact
        {
            Name = "Church Manager",
            Email = "admin@churchmanager.local"
        }
    });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Saisissez votre token JWT.\n\nExemple : **eyJhbGciOiJIUzI1NiIsInR5cCI...**"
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
});

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("ConnectionStrings:DefaultConnection is missing in configuration.");
builder.Services.AddDbContext<ChurchManagerContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddScoped<IPasswordHasher<Utilisateur>, PasswordHasher<Utilisateur>>();
builder.Services.AddScoped<IJwtTokenService, JwtTokenService>();

var jwtSection = builder.Configuration.GetSection("Jwt");
var jwtKey = jwtSection["Key"] ?? throw new InvalidOperationException("Jwt:Key is missing in configuration.");

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateIssuerSigningKey = true,
            ValidateLifetime = true,
            ValidIssuer = jwtSection["Issuer"],
            ValidAudience = jwtSection["Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy(AuthorizationPolicies.CanRead,
        policy => policy.RequireClaim(AuthorizationPolicies.PermissionClaimType, "READ"));

    options.AddPolicy(AuthorizationPolicies.CanCreate,
        policy => policy.RequireClaim(AuthorizationPolicies.PermissionClaimType, "CREATE"));

    options.AddPolicy(AuthorizationPolicies.CanUpdate,
        policy => policy.RequireClaim(AuthorizationPolicies.PermissionClaimType, "UPDATE"));

    options.AddPolicy(AuthorizationPolicies.CanDelete,
        policy => policy.RequireClaim(AuthorizationPolicies.PermissionClaimType, "DELETE"));
});

var app = builder.Build();

if (!app.Environment.IsProduction())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Church Manager API v1");
        options.RoutePrefix = "swagger";
        options.DocumentTitle = "Church Manager API";
        options.ConfigObject.AdditionalItems["persistAuthorization"] = true;
    });
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapGet("/", () => Results.Ok(new
{
    message = "Church Manager API is running.",
    docs = "/swagger",
    health = "/api/health"
})).ExcludeFromDescription();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ChurchManagerContext>();
    if (context.Database.IsRelational())
    {
        await context.Database.MigrateAsync();
    }
    else
    {
        await context.Database.EnsureCreatedAsync();
    }

    await DbInitializer.SeedAsync(scope.ServiceProvider, context);
}

app.Run();

public partial class Program;

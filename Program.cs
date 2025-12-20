using System.Text.Json.Serialization;
using BankApp.WebApi.Data;
using BankApp.WebApi.Models.Entities;
using BankApp.WebApi.Services;
using BankApp.WebApi.Services.Interface;
using BankApp.WebApi.Validators;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

//Add validators
builder.Services.AddValidatorsFromAssemblyContaining<RegisterValidator>();

// Add services to the container.
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
);

// Add Identity services
builder
    .Services.AddIdentity<ApplicationUser, IdentityRole<Guid>>()
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

builder
    .Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

//Configuring JWT authentication
builder
    .Services.AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        options.RequireHttpsMetadata = false;
        options.SaveToken = true;
        options.IncludeErrorDetails = true;

        var key = builder.Configuration["JwtConfig:Key"];
        if (string.IsNullOrEmpty(key))
        {
            throw new InvalidOperationException("JwtConfig:Key is missing from configuration.");
        }

        var issuer = builder.Configuration["JwtConfig:Issuer"];
        var audience = builder.Configuration["JwtConfig:Audience"];
        if (string.IsNullOrEmpty(issuer) || string.IsNullOrEmpty(audience))
        {
            throw new InvalidOperationException(
                "JwtConfig:Issuer or JwtConfig:Audience is missing from configuration."
            );
        }

#pragma warning disable IDE0300 // Simplify collection initialization
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidIssuer = issuer,
            ValidAudience = audience,
            IssuerSigningKey = new SymmetricSecurityKey(Convert.FromBase64String(key)),
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,

            ValidAlgorithms = new[] { SecurityAlgorithms.HmacSha512 },
            ClockSkew = TimeSpan.Zero,
        };
#pragma warning restore IDE0300 // Simplify collection initialization
    });

builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build();
});

// Register application services
builder.Services.AddScoped<IAccountServices, AccountServices>();
builder.Services.AddScoped<IProfileServices, ProfileServices>();
builder.Services.AddScoped<JwtService>();

var app = builder.Build();

// app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

﻿using HealthcareApp.Application.Services;
using HealthcareApp.Application.Features.Appointments.Commands;
using HealthcareApp.Infrastructure.Persistence;
using HealthcareApp.Infrastructure.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace HealthcareApp.API.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Database
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseNpgsql(connectionString));

        // JWT Configuration
        var jwtSettings = configuration.GetSection("JwtSettings");
        var jwtSecret = jwtSettings.GetValue<string>("Secret") 
            ?? throw new InvalidOperationException("JWT Secret not configured");
        var jwtIssuer = jwtSettings.GetValue<string>("Issuer") ?? "HealthcareApp";
        var jwtAudience = jwtSettings.GetValue<string>("Audience") ?? "HealthcareAppUser";
        var jwtExpirationMinutes = jwtSettings.GetValue<int>("ExpirationMinutes", 15);
        var refreshTokenExpiration = jwtSettings.GetValue<int>("RefreshTokenExpirationDays", 7);

        // Authentication Services
        services.AddSingleton<IPasswordService, PasswordService>();
        services.AddSingleton(new TokenService(
            sp => sp.GetRequiredService<ApplicationDbContext>(),
            jwtSecret,
            jwtIssuer,
            jwtAudience,
            jwtExpirationMinutes,
            refreshTokenExpiration
        ));

        // This is a workaround to inject DbContext into TokenService
        services.AddScoped<ITokenService>(sp =>
            new TokenService(
                sp.GetRequiredService<ApplicationDbContext>(),
                jwtSecret,
                jwtIssuer,
                jwtAudience,
                jwtExpirationMinutes,
                refreshTokenExpiration));

        services.AddScoped<IAuthenticationService, AuthenticationService>();

        // JWT Authentication
        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret)),
                ValidateIssuer = true,
                ValidIssuer = jwtIssuer,
                ValidateAudience = true,
                ValidAudience = jwtAudience,
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero
            };
        });

        services.AddAuthorization();

        // MediatR
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(
            typeof(CreateAppointmentCommand).Assembly));

        // AutoMapper
        services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

        // CORS
        services.AddCors(options =>
        {
            options.AddPolicy("AllowFrontend", builder =>
            {
                builder.AllowAnyOrigin()
                    .AllowAnyMethod()
                    .AllowAnyHeader();
            });
        });

        // Swagger
        services.AddSwaggerGen(options =>
        {
            options.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Name = "Authorization",
                Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                Description = "JWT Authorization header using the Bearer scheme"
            });

            options.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
            {
                {
                    new Microsoft.OpenApi.Models.OpenApiSecurityScheme
                    {
                        Reference = new Microsoft.OpenApi.Models.OpenApiReference
                        {
                            Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                            Id = "Bearer"
                        }
                    },
                    new string[] { }
                }
            });
        });

        return services;
    }
}


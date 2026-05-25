using Domain.Contracts;
using Domain.Entities;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Persistance;
using Persistance.Dates;
using Persistance.Identity;
using Persistance.Repositories;
using StackExchange.Redis;
using System.Security.Claims;
using System.Text;

namespace E_Commerce.Extensions
{
    public static class InfraStructureServiceExtensions
    {
        public static IServiceCollection AddInfraStructureServices(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            // ================= SERVICES =================

            services.AddScoped<IDbInitializer, DbInitializer>();

            services.AddScoped<IUnitOfWork, UnitOfWork>();

            // ================= DATABASE =================

            services.AddDbContext<StoreDBContext>(options =>
                options.UseSqlServer(
                    configuration.GetConnectionString(
                        "DefaultConnection"
                    )
                )
            );

            services.AddDbContext<StoreIdentityContext>(options =>
                options.UseSqlServer(
                    configuration.GetConnectionString(
                        "IdentityConnection"
                    )
                )
            );

            // ================= REDIS =================

            services.AddSingleton<IConnectionMultiplexer>(
                _ => ConnectionMultiplexer.Connect(
                    configuration.GetConnectionString("Redis")!
                )
            );

            // ================= IDENTITY =================

            services.AddIdentity<User, IdentityRole>(options =>
            {
                options.Password.RequireDigit = true;

                options.Password.RequireUppercase = false;

                options.Password.RequireLowercase = false;

                options.Password.RequireNonAlphanumeric = false;

                options.Password.RequiredLength = 8;
            })
            .AddEntityFrameworkStores<StoreIdentityContext>()
            .AddDefaultTokenProviders();

            // ================= منع الـ Cookies Redirect =================

            services.ConfigureApplicationCookie(options =>
            {
                options.Events.OnRedirectToLogin = context =>
                {
                    context.Response.StatusCode = 401;
                    return Task.CompletedTask;
                };

                options.Events.OnRedirectToAccessDenied = context =>
                {
                    context.Response.StatusCode = 403;
                    return Task.CompletedTask;
                };
            });

            // ================= JWT AUTH =================

            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme =
                    JwtBearerDefaults.AuthenticationScheme;

                options.DefaultChallengeScheme =
                    JwtBearerDefaults.AuthenticationScheme;

                options.DefaultScheme =
                    JwtBearerDefaults.AuthenticationScheme;
            })

            .AddJwtBearer(options =>
            {
                options.RequireHttpsMetadata = false;

                options.SaveToken = true;

                options.TokenValidationParameters =
                    new TokenValidationParameters
                    {
                        ValidateIssuer = true,

                        ValidateAudience = true,

                        ValidateLifetime = true,

                        ValidateIssuerSigningKey = true,

                        ValidIssuer =
                            configuration["JwtSettings:Issuer"],

                        ValidAudience =
                            configuration["JwtSettings:Audience"],

                        IssuerSigningKey =
                            new SymmetricSecurityKey(
                                Encoding.UTF8.GetBytes(
                                    configuration["JwtSettings:SecretKey"]!
                                )
                            ),

                        RoleClaimType = ClaimTypes.Role
                    };

                // ================= JWT EVENTS =================

                options.Events = new JwtBearerEvents
                {
                    // Unauthorized
                    OnChallenge = context =>
                    {
                        context.HandleResponse();

                        context.Response.StatusCode = 401;

                        context.Response.ContentType =
                            "application/json";

                        return context.Response.WriteAsync(
                            "{\"error\": \"Unauthorized - Invalid Token\"}"
                        );
                    },

                    // Forbidden
                    OnForbidden = context =>
                    {
                        context.Response.StatusCode = 403;

                        context.Response.ContentType =
                            "application/json";

                        return context.Response.WriteAsync(
                            "{\"error\": \"Forbidden - You do not have permission\"}"
                        );
                    }
                };
            });

            return services;
        }
    }
}
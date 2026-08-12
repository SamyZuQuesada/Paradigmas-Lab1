using LibraryService.Application.Interfaces;
using LibraryService.Application.Services;
using LibraryService.Domain.Entities;
using LibraryService.Infrastructure.Security;
using LibraryService.WebAPI.Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Newtonsoft.Json;
using System;
using System.Linq;
using System.Text;

namespace LibraryService.WebAPI
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        public void ConfigureServices(IServiceCollection services)
        {
            var jwtSettings = Configuration
                                .GetSection("JwtSettings")
                                .Get<JwtSettings>()
                                ?? new JwtSettings
                                {
                                    SecretKey = "a_very_long_super_secret_key_here_for_testing_purposes",
                                    Issuer = "MyApp",
                                    Audience = "localhost:80"
                                };

            services.AddSingleton(jwtSettings);
            services.AddScoped<IAuthenticationService, LibraryService.Features.Auth.AuthFeatureService>();
            services.AddTransient<ILibrariesService, LibraryService.Features.Libraries.LibrariesFeatureService>();
            services.AddTransient<IBooksService, LibraryService.Features.Books.BooksFeatureService>();

            var authBuilder = services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            });

            if (!services.Any(s => s.ServiceType == typeof(JwtBearerHandler)))
            {
                authBuilder.AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters()
                    {
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.SecretKey)),
                        ValidateIssuer = true,
                        ValidIssuer = jwtSettings.Issuer,
                        ValidateAudience = true,
                        ValidAudience = jwtSettings.Audience,
                        ValidateLifetime = true,
                        ClockSkew = TimeSpan.Zero
                    };
                });
            }

            services.AddAuthorization();

            services.AddCors(o => o.AddPolicy("Frontend", p => p
                .WithOrigins("http://localhost:5173")
                .AllowAnyHeader()
                .AllowAnyMethod()));

            services.AddDbContext<LibraryContext>(options =>
            {
                options.UseSqlite("DataSource=file:memdb1?mode=memory&cache=shared")
                       .EnableSensitiveDataLogging();
            });

            services.AddControllers()
                .AddNewtonsoftJson(options =>
                {
                    options.SerializerSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
                    options.SerializerSettings.NullValueHandling = NullValueHandling.Ignore;
                });

            services.AddSwaggerGen(c =>
            {
                if (!c.SwaggerGeneratorOptions.SwaggerDocs.ContainsKey("v1"))
                {
                    c.SwaggerDoc("v1", new OpenApiInfo
                    {
                        Title = "LibraryService API",
                        Version = "v1",
                        Description = "A simple example ASP.NET Core Web API for LibraryService"
                    });
                }
            });
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();

                app.UseSwagger();
                app.UseSwaggerUI(c =>
                {
                    c.SwaggerEndpoint("/swagger/v1/swagger.json", "LibraryService API v1");
                });
            }

            app.UseRouting();
            app.UseCors("Frontend");
            app.UseAuthentication();
            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
        }
    }
}


    using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Http;
using System.Data.Entity;
using Newtonsoft.Json;
using WebOptimizer;

    namespace Bookstore.Web
    {
        public class Program
        {
            public static void Main(string[] args)
            {
                var builder = WebApplication.CreateBuilder(args);

                // Add connection strings from Web.config
                builder.Configuration.GetSection("ConnectionStrings")
                    .GetChildren().ToList()
                    .ForEach(x => builder.Services.AddSingleton(
                        new ConnectionStringSettings
                        {
                            Name = x.Key,
                            ConnectionString = x.Value,
                            ProviderName = "System.Data.SqlClient"
                        }));

                // Store configuration in static ConfigurationManager
                ConfigurationManager.Configuration = builder.Configuration;

                // Add services to the container (formerly ConfigureServices)
                builder.Services.AddControllersWithViews()
                    .AddNewtonsoftJson(options =>
                    {
                        // Configure JSON serialization options
                        options.SerializerSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
                    });

                // Register areas
                builder.Services.AddMvc()
                    .AddMvcOptions(options => {
                        // Add any MVC options here
                    });

                // Add bundling and minification services
                builder.Services.AddWebOptimizer(pipeline =>
                {
                    // Configure bundles here
                });

                // Configure client validation
                builder.Services.Configure<MvcOptions>(options =>
                {
                    options.ModelBindingMessageProvider.SetValueIsInvalidAccessor(
                        (x) => $"The value '{x}' is invalid.");
                    options.ModelBindingMessageProvider.SetValueMustBeANumberAccessor(
                        (x) => $"The field {x} must be a number.");
                });

                // EF6 doesn't need explicit registration in ASP.NET Core

                // Add application services based on configuration
                var environment = builder.Configuration["Environment"] ?? "Development";
                var authService = builder.Configuration["Services/Authentication"] ?? "local";
                var databaseService = builder.Configuration["Services/Database"] ?? "local";
                var fileService = builder.Configuration["Services/FileService"] ?? "local";
                var imageValidationService = builder.Configuration["Services/ImageValidationService"] ?? "local";
                var loggingService = builder.Configuration["Services/LoggingService"] ?? "local";

                // Register services based on configuration

                //Added Services


                var app = builder.Build();

                // Configure the HTTP request pipeline (formerly Configure method)
                if (app.Environment.IsDevelopment())
                {
                    app.UseDeveloperExceptionPage();
                }
                else
                {
                    app.UseExceptionHandler("/Home/Error");
                    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                    app.UseHsts();
                }

                app.UseHttpsRedirection();
                app.UseStaticFiles();

                // Add WebOptimizer middleware
                app.UseWebOptimizer();

                //Added Middleware

                app.UseRouting();

                app.UseAuthorization();

                app.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}");

                // Register area routes
                app.MapControllerRoute(
                    name: "areas",
                    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

                // Configure global exception handling
                var logger = app.Services.GetRequiredService<ILogger<Program>>();
                app.UseExceptionHandler(errorApp =>
                {
                    errorApp.Run(async context =>
                    {
                        var exceptionHandlerPathFeature = context.Features.Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerPathFeature>();
                        var exception = exceptionHandlerPathFeature?.Error;

                        if (exception != null)
                        {
                            logger.LogError(exception, "An unhandled exception occurred");
                        }

                        await Task.CompletedTask;
                    });
                });

                app.Run();
            }
        }

        public class ConfigurationManager
        {
            public static IConfiguration Configuration { get; set; }
        }

        public class ConnectionStringSettings
        {
            public string Name { get; set; }
            public string ConnectionString { get; set; }
            public string ProviderName { get; set; }
        }

        // Classes to replace the functionality of the old ASP.NET Framework components
        public static class FilterConfig
        {
            public static void RegisterGlobalFilters(GlobalFilterCollection filters)
            {
                // This method is now handled by middleware in Program.cs
            }
        }

        public static class RouteConfig
        {
            public static void RegisterRoutes(RouteCollection routes)
            {
                // This method is now handled by app.MapControllerRoute in Program.cs
            }
        }

        public static class BundleConfig
        {
            public static void RegisterBundles(BundleCollection bundles)
            {
                // This method is now handled by WebOptimizer in Program.cs
            }
        }

        // These are stub classes to allow compilation - they're not used in ASP.NET Core
        public class GlobalFilterCollection {}
        public class RouteCollection {}
        public class BundleCollection {}
    }

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.EntityFrameworkCore;
using NLog;
using NLog.Web;
using WebApplication2.Models;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace WebApplication2
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var logger = NLog.LogManager.Setup()
                .LoadConfigurationFromFile("nlog.config") // ✅ Load config file
                .GetCurrentClassLogger();

            var builder = WebApplication.CreateBuilder(args);

           // builder.Logging.ClearProviders();
           /// builder.Logging.SetMinimumLevel(Microsoft.Extensions.Logging.LogLevel.Trace);
            builder.Host.UseNLog();
            builder.Services.AddIdentity<IdentityUser, IdentityRole>(
                 options => {
                     options.Password.RequiredLength = 10;
                     options.Password.RequiredUniqueChars = 3;
                 }).AddEntityFrameworkStores<AppDbContext>();

            /*builder.Services.Configure<IdentityOptions>(
                options => {
                    options.Password.RequiredLength = 10;
                    options.Password.RequiredUniqueChars = 3;
                }); */
            // Add services to the container.
            builder.Services.AddMvc(config => {
                var policy = new AuthorizationPolicyBuilder()
                                .RequireAuthenticatedUser()
                                .Build();
                config.Filters.Add(new AuthorizeFilter(policy));
            });

            builder.Services.AddControllersWithViews();
            builder.Services.AddTransient<IEmployeeRepository, SqlEmployeeRepositoryClass>();
            // builder.Services.AddDbContextPool<AppDbContext>(
            builder.Services.AddDbContextPool<AppDbContext>(
                options => options.UseSqlServer(builder.Configuration.GetConnectionString("EmployeeDb")));

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                //app.UseStatusCodePagesWithRedirects("/Error/{0}");
                //app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

                app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseAuthentication();

            app.UseRouting();

            app.UseAuthorization();

           app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}

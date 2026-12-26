using BonusPlus.Common.Extensions;
using BonusPlus.Data;
using BonusPlus.Data.Entities;
using BonusPlus.Data.Seed;
using BonusPlus.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BonusPlus
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllersWithViews(options =>
            {
                // Проверява anti-forgery токена при всяка POST заявка (защита от CSRF).
                options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
                options.UseBulgarianMessages();
            });

            builder.Services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
            {
                options.SignIn.RequireConfirmedAccount = false;
                options.User.RequireUniqueEmail = true;

                options.Password.RequireDigit = true;
                options.Password.RequiredLength = 6;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequireUppercase = true;
                options.Password.RequireLowercase = false;
            })
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddErrorDescriber<BulgarianIdentityErrorDescriber>()
            .AddDefaultTokenProviders();

            // Проверява потребителя при всяка заявка, а не на 30 минути. Така деактивиран
            // служител или човек със сменена роля губи старите си права веднага.
            builder.Services.Configure<SecurityStampValidatorOptions>(options =>
                options.ValidationInterval = TimeSpan.Zero);

            builder.Services.ConfigureApplicationCookie(options =>
            {
                options.LoginPath = "/Identity/Account/Login";
                options.AccessDeniedPath = "/Home/AccessDenied";
            });

            builder.Services.AddScoped<BonusService>();
            builder.Services.AddRazorPages();

            var app = builder.Build();

            using (var scope = app.Services.CreateScope())
            {
                var services = scope.ServiceProvider;

                // Създава базата или прилага новите миграции.
                services.GetRequiredService<ApplicationDbContext>().Database.Migrate();
                await RoleSeed.InitializeAsync(services);
                await AdminSeed.InitializeAsync(services);

                if (app.Environment.IsDevelopment())
                    await DemoSeed.InitializeAsync(services);
            }

            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            // Показва наша страница при непознат адрес (404) или отказана заявка (400).
            app.UseStatusCodePagesWithReExecute("/Home/Status/{0}");

            // Числата и датите се показват по български.
            app.UseRequestLocalization("bg-BG");

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapRazorPages();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}

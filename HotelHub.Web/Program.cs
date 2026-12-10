using HotelHub.Data;
using HotelHub.Data.Models.Auth;
using HotelHub.Data.Seeding;
using HotelHub.Services.Hotels;
using HotelHub.Services.Nomenclatures;
using HotelHub.Web.Infrastructure;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

namespace HotelHub.Web
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Bulgarian everywhere (dates, names), but a dot as the decimal separator:
            // <input type="number"> always sends "80.50", and the server must not depend on the machine's language
            var culture = (CultureInfo)CultureInfo.GetCultureInfo("bg-BG").Clone();
            culture.NumberFormat.NumberDecimalSeparator = ".";
            CultureInfo.DefaultThreadCurrentCulture = culture;
            CultureInfo.DefaultThreadCurrentUICulture = culture;

            // Add services to the container.
            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
            builder.Services.AddHttpContextAccessor();
            builder.Services.AddScoped<ICurrentUser, HttpCurrentUser>();
            builder.Services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(connectionString));
            builder.Services.AddDatabaseDeveloperPageExceptionFilter();

            builder.Services.AddDefaultIdentity<ApplicationUser>(options => options.SignIn.RequireConfirmedAccount = false)
                .AddRoles<IdentityRole<Guid>>()
                .AddEntityFrameworkStores<ApplicationDbContext>();
            builder.Services.AddControllersWithViews();
            builder.Services.AddRouting(options => {
                // generated links and redirects are lowercase (/admin/hotels/details/...); incoming URLs match in any case
                options.LowercaseUrls = true;
                // {controller:slugify} in a route pattern: MealPlans <-> meal-plans
                options.ConstraintMap["slugify"] = typeof(SlugifyParameterTransformer);
            });

            // services
            builder.Services.AddScoped<INomenclatureService, NomenclatureService>();
            builder.Services.AddScoped<IHotelService, HotelService>();
            builder.Services.AddScoped<IHotelRoomTypeService, HotelRoomTypeService>();
            builder.Services.AddScoped<IHotelMealPlanService, HotelMealPlanService>();

            var app = builder.Build();

            // init company
            using (var scope = app.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                await CompanySeeder.SeedAsync(db, builder.Configuration.GetSection("Company").Get<CompanySettings>());
            }

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                // Seed database with initial Admin user in Development
                using (var scope = app.Services.CreateScope())
                {
                    var services = scope.ServiceProvider;
                    await DbSeeder.SeedAsync(services);
                }

                app.UseMigrationsEndPoint();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapStaticAssets();
            // /Admin → началната страница на администрацията е списъкът с хотели
            app.MapAreaControllerRoute(
                name: "admin",
                areaName: "Admin",
                pattern: "admin/{controller:slugify=Hotels}/{action:slugify=Index}/{id?}")
                .WithStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller:slugify=Home}/{action:slugify=Index}/{id?}")
                .WithStaticAssets();
            app.MapRazorPages()
               .WithStaticAssets();

            await app.RunAsync();
        }
    }
}
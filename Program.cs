using WebApplication6.Models;

namespace WebApplication6
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // ✅ Enable CORS
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAll", policy =>
                {
                    policy.AllowAnyOrigin()
                          .AllowAnyMethod()
                          .AllowAnyHeader();
                });
            });

            // ✅ Register repository
            builder.Services.AddSingleton<EmployeeRepository>();

            // ✅ Add MVC Controllers
            builder.Services.AddControllersWithViews();

            var app = builder.Build();

            // ✅ Use CORS (AFTER building)
            app.UseCors("AllowAll");

            // ✅ Configure the HTTP request pipeline
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthorization();

            // ✅ Map API & MVC routes
            app.MapControllers(); // This enables your API routes like /api/Employee
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}

using Bilet17.DAL.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Bilet17
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddControllersWithViews();



            builder.Services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("Default"))
            );
            
            var app = builder.Build();





            app.MapControllerRoute(
                name: "areas",
                pattern: "{area:exists}/{controller=DashBoard}/{action=index}/{id?}");

            app.MapControllerRoute(
                name: "default",
                pattern:"{controller=home}/{action=index}/{id?}"
                );




            app.UseStaticFiles();
            app.Run();
        }
    }
}

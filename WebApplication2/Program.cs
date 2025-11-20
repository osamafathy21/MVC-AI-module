using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;

namespace WebApplication2
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddHttpClient<GeminiN8nService>();

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
            }
            app.UseRouting();

            app.UseAuthorization();

            // Redirect root URL to AI controller Index action
            app.MapGet("/", context =>
            {
                context.Response.Redirect("/AI/Index");
                return Task.CompletedTask;
            });

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=AI}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}

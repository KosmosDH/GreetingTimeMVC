using GreetingTimeMVC.Services;
using GreetingTimeMVC.Services.Implementations;
using System;

namespace GreetingTimeMVC
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            
            builder.Services.AddControllers();
            builder.Services.AddScoped<IGreetingsMessage, GreetingsMessage>();

            var app = builder.Build();

            app.MapControllerRoute("default", "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}

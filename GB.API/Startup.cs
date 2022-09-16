using GB.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace GB.API
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        public void RegisterServices(IServiceCollection services)
        {
            services.AddDbContext<GuestBookDbContext>(options =>
        options.UseSqlServer(Configuration.GetConnectionString("GuestBook_DB_Conn")));
            services.AddRazorPages();
        }

        public void SetupMiddleWares(WebApplication app, IWebHostEnvironment env)
        {
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }
            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseRouting();
            app.UseAuthorization();
            app.MapRazorPages();
            app.Run();
        }
    }
}

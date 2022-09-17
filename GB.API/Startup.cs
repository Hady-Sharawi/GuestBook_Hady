using GB.Core.Interfaces.ICommon;
using GB.Infrastructure.Common;
using GB.Infrastructure;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using GB.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using GB.Core.Interfaces.IServices;
using GB.Application.Services;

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

            services.AddIdentity<ExtendedUser, IdentityRole>()
                .AddEntityFrameworkStores<GuestBookDbContext>();

            services.AddTransient<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IApplicationUserService, ApplicationUserService>();
            services.AddScoped<IMessageService, MessageService>();

            services.AddRazorPages();
            services.AddCors(c =>
            {
                c.AddPolicy("AllowOrigin", options => options.AllowAnyOrigin());
            });
            services.AddAuthorization(options =>
            {
                options.AddPolicy("AccessRights", policy =>
                  policy.RequireRole("SuperAdmin", "GuestBookUser"));
            });

            services.AddAuthentication(options => {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(jwt => {
                var key = Encoding.ASCII.GetBytes("TestKey62518217");

                jwt.SaveToken = true;
                jwt.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ValidateLifetime = true,
                    RequireExpirationTime = false
                };
            });
        }

        public void SetupMiddleWares(WebApplication app, IWebHostEnvironment env)
        {
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }
            app.UseCors(builder => builder
                .AllowAnyHeader()
                .AllowAnyMethod()
                .SetIsOriginAllowed(_ => true)
                .AllowCredentials()
                );

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseRouting();
            app.UseAuthorization();
            app.MapRazorPages();
            app.Run();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllerRoute(
                    name: "Login",
                    pattern: "{controller=Login}/{action=Index}/{id?}");

            });
        }
    }
}

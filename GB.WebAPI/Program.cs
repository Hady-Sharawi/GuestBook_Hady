using AutoMapper;
using GB.Application.Services;
using GB.Core.Interfaces.ICommon;
using GB.Core.Interfaces.IServices;
using GB.Infrastructure;
using GB.Infrastructure.Common;
using GB.Infrastructure.Identity;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// register services
builder.Services.AddDbContext<GuestBookDbContext>(options =>
                    options.UseSqlServer("Server=HADY\\SQLEXPRESS;Database=GuestBook_Hady;User Id=sa;Password=Pa$$w0rd;Trusted_Connection=True;MultipleActiveResultSets=True;"));

builder.Services.AddIdentity<ExtendedUser, IdentityRole>()
    .AddEntityFrameworkStores<GuestBookDbContext>();

builder.Services.AddTransient<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IApplicationUserService, ApplicationUserService>();
builder.Services.AddScoped<IMessageService, MessageService>();

builder.Services.AddRazorPages();
builder.Services.AddCors(c =>
{
    c.AddPolicy("AllowOrigin", options => options.AllowAnyOrigin());
});
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AccessRights", policy =>
      policy.RequireRole("SuperAdmin", "GuestBookUser"));
});
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddAuthentication(options => {
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(jwt => {
    var key = Encoding.UTF8.GetBytes("9876543211234567");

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


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
//app.UseEndpoints(endpoints =>
//{
//    endpoints.MapControllerRoute(
//        name: "Account",
//        pattern: "{controller=Account}/{action=Index}/{id?}");

//});

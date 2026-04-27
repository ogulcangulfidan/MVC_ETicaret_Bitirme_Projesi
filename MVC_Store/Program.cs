using AspNetCoreGeneratedDocument;
using Entites.Models;
using Microsoft.EntityFrameworkCore;
using MVC_Store.Models;
using Repositories;
using Repositories.Contracts;
using Services;
using Services.Contracts;
using MVC_Store.Infrastructure.Extensions;
using Microsoft.AspNetCore.Identity;
using MVC_Store.Infrastructure.MailSender;
namespace MVC_Store
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();
            builder.Services.AddRazorPages();//Razor Page i dahil ettik

            //Kendi Servis Extension Clasýmýzdan Çözdük!!!!!...
            builder.Services.ConfigureDbContext(builder.Configuration);

            //Session kaydý
            //Buranýn Kaydý Service Extension içindeki ConfigureSession Metotunda.
            builder.Services.ConfigureSession();
            builder.Services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();


            //Repositories
            //ServiceExtension Classýnda ConfigureRepository metodunda çözdük
            builder.Services.ConfigureRepository();

            //Services
            //Service Extension Metodunda ConfigureService metodunda çözdük.
            builder.Services.ConfigureService();

            //ServiceExtensþon Üzerinden çözdük...
            builder.Services.ConfigureIdentity();

            //Mailkit Servis kaydý
            builder.Services.AddScoped<IEmailService, EmailService>();
            //AutoMapper kaydý
            builder.Services.AddAutoMapper(typeof(Program));

            //Routing mekanizmasýný Burada Çözdük=>Service Extension Dosyasýnýn içinde 
            builder.Services.ConfigureRouting();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }
            app.ConfigureLocalization();
            
            app.UseHttpsRedirection();
            app.UseRouting();
            //Session Etkinleþtirme
            app.UseSession();
            //=>Apllication Extension Dosyasýnda Localization iþlemi yaptýk.
            
            
            //Routing mekanizmasý bozulmmamasý için Routing ile Endpointin arasýna koyduk...
            app.UseAuthentication();
            app.UseAuthorization();
            //Otomatik Migration oluþturma Metodu Applicateion extensiondan çözdük.
            app.ConfigureAndCheckMigration();
            //Websitesinin Adminin Beliledik ApplicationExtension içinde çözdük!!!!!
            app.ConfigureDefaultAdminUser();
            app.UseEndpoints(
                endpoints =>
                {
                    endpoints.ConfigureEndPoint();
                }

 

                );
            


            app.MapStaticAssets();
           

            app.Run();
        }
    }
}

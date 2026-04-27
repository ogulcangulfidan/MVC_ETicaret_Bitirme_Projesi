using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Repositories;
using System.Threading.Tasks;

namespace MVC_Store.Infrastructure.Extensions
{
    public  static class ApplicationExtension
    {
        public static void ConfigureAndCheckMigration(this IApplicationBuilder builder)
        {
            //İhtiyacımız olan repository contexi burdan çözdük...
            RepositoryContext context = builder
                .ApplicationServices
                .CreateScope()
                .ServiceProvider
                .GetRequiredService<RepositoryContext>();

            //Bekleyen migration varsa migrate et bekleme
            //böylece database update komutuna ihtiyacımız kalmadı.
            if (context.Database.GetPendingMigrations().Any())
            {
                context.Database.Migrate();
            }
        }


        //Uygulamanın Desteklediği Para Birimi ,yüzdelik vs... 
        public static void ConfigureLocalization(this WebApplication application)
        {
            application.UseRequestLocalization(
                options =>
                {
                    options.AddSupportedCultures("tr-TR","de-DE","en-US")
                    .AddSupportedUICultures("tr-tr","en-us","de-de")
                    .SetDefaultCulture("tr-Tr");
                }
                );
        }
        /// <summary>
        /// Bu Methodda Admin User Sayfanın Adminini Oluşturduk....
        /// </summary>
        /// <param name="builder"></param>
        /// <exception cref="Exception"></exception>
        public static async void ConfigureDefaultAdminUser(this IApplicationBuilder builder)
        {
            using var scope =builder.ApplicationServices.CreateScope();
            const string AdminUser = "Admin";
            //Identity Kütüphanesinin zorunululuğundan dolayı şifreye bir tane alpha numeric olmayan karakter koymak zorundayız!!!
            const string Paasword = "Admin12345!";
            //Usermnager
            UserManager<IdentityUser> userManager=scope
                .ServiceProvider
                .GetRequiredService<UserManager<IdentityUser>>();

            //RoleManager
            RoleManager<IdentityRole> roleManager = scope
                .ServiceProvider
                .GetRequiredService<RoleManager<IdentityRole>>();

            //Asenkron bir ifade kullanıyorsan mutalak başına await koy ve ilgili methoda async ifadessini ekle
            IdentityUser user = await userManager.FindByNameAsync(AdminUser);

            //Bir User oluşturduk
            if (user is null)
            {
                user = new IdentityUser
                {
                    Email = "ogulcan.gulfidan@gmail.com",
                    PhoneNumber = "5556662233",
                    UserName=AdminUser,
                    
                };

                var result = await userManager.CreateAsync(user,Paasword);

                if (!result.Succeeded)
                {
                    throw new Exception("Admin Oluşturulamadı");
                }
                //IEnumurable formatta bir string dizisine ihtiyacımız var o yüzden  toList Yazdık.
                ;
                var roleResult = await userManager.AddToRolesAsync(user,
                    roleManager.Roles.Select(r=>r.Name).ToList());

                if (!roleResult.Succeeded)
                {
                    throw new Exception("Admin Rolü Oluşturulamadı");
                }
            }
        }


    }
}

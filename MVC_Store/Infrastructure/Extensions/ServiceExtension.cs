using Entites.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.EntityFrameworkCore;
using MVC_Store.Models;
using Repositories;
using Repositories.Contracts;
using Services;
using Services.Contracts;

namespace MVC_Store.Infrastructure.Extensions
{
    public static class ServiceExtension
    {
        //Burada Program.cs içindeki DbContext ve Session işlemlerini Burada Çözmüş olduk Artık Program.cs içinde sadece bu metotlarla Çağırabiliriz.
        //Extension metotlarda this ile başlayan parametere genişleteceğimiz ifadedir Onu Program.cs İçinde Ayrıca Çağırmamıza gerek yok.
        public static void ConfigureDbContext(this IServiceCollection service,IConfiguration configuration)
        {
            service.AddDbContext<RepositoryContext>(
               options =>
               {
                   options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"), b => b.MigrationsAssembly("MVC_Store"));
                   options.EnableSensitiveDataLogging(true);//Kullanıcı Bilgileri gibi hassas bilgilerin gösterilmesini sağlar.Production a çıkınca kapat!!!!!!
               }
               );
        }

        public static void ConfigureSession(this IServiceCollection service)
        {
            service.AddDistributedMemoryCache();
            service.AddSession(options =>
            {
                options.Cookie.Name = "EticaretSession";
                options.IdleTimeout = TimeSpan.FromMinutes(10);

            });
            //Cart servis Kaydı
            //Cart nesnesi oluştururken bana bir tane sessionCart classı üret.
            service.AddScoped<Card>(c => SessionCart.Getcard(c));
        }

        public static void ConfigureRepository(this IServiceCollection service)
        {
            service.AddScoped<IProductRepository, ProductRepository>();
            service.AddScoped<ICategoryRepository, CategoryRepository>();
            service.AddScoped<IRepositoryManager, RepositoryManager>();
            service.AddScoped<ICommentRepository, CommentRepository>();
            service.AddScoped<IOrderRepository, OrderRepository>();
        }

        public static void ConfigureService(this IServiceCollection service)
        {
            service.AddScoped<IProductService, ProductService>();
            service.AddScoped<ICategoryService, CategoryService>();
            service.AddScoped<IServiceManager, ServiceManager>();
            service.AddScoped<ICommentService, CommentService>();
            service.AddScoped<IOrderService, OrderService>();
            service.AddScoped<IAuthService, AuthService>();
        }

        public static void ConfigureEndPoint(this IEndpointRouteBuilder endpoint)
        {
            endpoint.MapAreaControllerRoute(name: "Admin", areaName: "Admin", pattern: "Admin/{controller=DashBoard}/{action=Index}/{id?}");

            endpoint.MapControllerRoute(
       name: "default",
       pattern: "{controller=Home}/{action=Index}/{id?}")
       .WithStaticAssets();

            endpoint.MapRazorPages();//Sayfanın Razor Page yapılandırması
        }

        //Endpointlerin Yapısının Nasıl işletileceğini Belirledim
        public static void ConfigureRouting(this IServiceCollection service)
        {
            service.AddRouting(options =>
            {
                //Endpoint ifadelerinin Küçük harf olmasını sağlar.
                options.LowercaseUrls = true;
                //Endpointlerin Sonunda slash ifadesi koyar.
                options.AppendTrailingSlash = false;
            }

                );
        }

        public static void ConfigureIdentity(this IServiceCollection service)
        {
            //Identity Yapılandırması
            service.AddIdentity<IdentityUser, IdentityRole>(
                options =>
                {
                    options.SignIn.RequireConfirmedAccount = false;
                    options.User.RequireUniqueEmail = true;
                    options.Password.RequireUppercase = true;
                    options.Password.RequireDigit = true;
                    options.Password.RequireLowercase = true;
                    options.Password.RequiredLength = 6;
                }
                ).AddEntityFrameworkStores<RepositoryContext>()
                .AddDefaultTokenProviders();
        }
    }
}

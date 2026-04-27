using Entites.Models;
using MVC_Store.Infrastructure.Extensions;
using System.Text.Json.Serialization;
namespace MVC_Store.Models
{
    public class SessionCart:Card
    {
        //Sessiondan  ekleme silme güncelleme yapmak istiyorum.
        [JsonIgnore]
        public ISession? Session { get; set; }
        public static Card Getcard(IServiceProvider serviceProvider)
        {
            ISession session=serviceProvider.GetRequiredService<IHttpContextAccessor>()
                .HttpContext.Session;
            SessionCart cart = session.GetJson<SessionCart>("cart") ?? new SessionCart();
            cart.Session = session;
            return cart;
        }

        public override void AddItem(Product product, int quanities)
        {
            base.AddItem(product, quanities);
            Session?.SetJson<SessionCart>("cart", this);

        }

        public override void RemoveItem(Product product)
        {
            base.RemoveItem(product);
            Session?.SetJson<SessionCart>("cart", this);
        }
        public override void ClearItems()
        {
            base.ClearItems();
            Session?.Remove("cart");
        }
    }
}

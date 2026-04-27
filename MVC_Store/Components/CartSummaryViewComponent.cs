using Entites.Models;
using Microsoft.AspNetCore.Mvc;

namespace MVC_Store.Components
{
    public class CartSummaryViewComponent:ViewComponent
    {
        private readonly Card card;
        public CartSummaryViewComponent(Card cardService)
        {
            card= cardService;
        }

        public string Invoke()
        {
            var widget = card.Lines.Count.ToString();
            return widget;
        }
    }
}

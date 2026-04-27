using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entites.RequsetParameters
{
    public class ProductRequestParameters:RequestParameters
    {
        public int? CategoryId { get; set; }
        public int? MinPrice { get; set; }
        public int? MaxPrice { get; set; }
        public bool isValid => MaxPrice > MinPrice;

        //Sayfalama Alanı
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 2;//Kaç sayfa görüntüleneceğini belirledim.

    }
}

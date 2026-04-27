using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entites.Models
{
    public class Comment
    {
        public int Id { get; set; }
        public string Customer { get; set; }
        public string? Content { get; set; }
        public DateTime Date { get; set; }

        //F.K
        public int? ProductId { get; set; }
        public Product? Product{ get; set; }
    }
}

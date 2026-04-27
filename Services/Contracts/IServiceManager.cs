using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Contracts
{
    public interface IServiceManager
    {
        IProductService Products { get; }
        ICategoryService Categories { get; }

        ICommentService Comments { get; }

        IOrderService Orders { get; }
         IAuthService Auth { get; }
    }
}

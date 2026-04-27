using Services.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class ServiceManager : IServiceManager
    {
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;
        private readonly ICommentService _commentService;
        private readonly IOrderService _orderService;
        private readonly IAuthService _authService;
        public ServiceManager(IProductService productService,ICategoryService categoryService,ICommentService commentService,IOrderService orderService,IAuthService authService)
        {
            _productService= productService;
            _categoryService= categoryService;
            _commentService= commentService;
            _orderService = orderService;
            _authService = authService;
        }
        public IProductService Products => _productService;

        public ICategoryService Categories => _categoryService;

        public ICommentService Comments => _commentService;

        public IOrderService Orders => _orderService;

        public IAuthService Auth => _authService;
    }
}

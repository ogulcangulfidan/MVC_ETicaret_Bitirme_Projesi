using Repositories.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories
{
    public sealed class RepositoryManager : IRepositoryManager
    {
        //Unit Of Work
        private readonly IProductRepository _productRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly ICommentRepository _commentRepository;
        private readonly RepositoryContext _repositoryContext;
        private readonly IOrderRepository _orderRepository;
        public RepositoryManager(IProductRepository productRepository,ICategoryRepository categoryRepository,RepositoryContext repositoryContext,ICommentRepository commentRepository,IOrderRepository orderRepository)
        {
            _productRepository = productRepository;
            _categoryRepository = categoryRepository;
            _repositoryContext = repositoryContext;
            _commentRepository = commentRepository;
            _orderRepository = orderRepository;
        }
        public IProductRepository Products => _productRepository;

        public ICategoryRepository Categories => _categoryRepository;

        public ICommentRepository Comments => _commentRepository;

        public IOrderRepository Orders => _orderRepository;

        public void Save()
        {
            _repositoryContext.SaveChanges();
        }
    }
}

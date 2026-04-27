using Entites.Models;
using Repositories.Contracts;
using Services.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class CommentService : ICommentService
    {
        private readonly IRepositoryManager _repositoryManager;
        public CommentService(IRepositoryManager repositoryManager)
        {
            _repositoryManager = repositoryManager;
        }
        public void AddComment(Comment comment)
        {
            _repositoryManager.Comments.Add(comment);
            _repositoryManager.Save();
        }

        public void DeleteComment(int id)
        {
            _repositoryManager.Comments.DeleteComment(id);
            _repositoryManager.Save();
        }

        public IEnumerable<Comment> GetComments()
        {
            return _repositoryManager.Comments.GetAllComments();
        }
    }
}

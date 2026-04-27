using Entites.Models;
using Repositories.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories
{
    public sealed class CommentRepository:ICommentRepository
    {
        private readonly RepositoryContext _context;
        public CommentRepository(RepositoryContext context)
        {
            _context = context;
        }

        public void Add(Comment comment)
        {
            _context.Comments.Add(comment);
        }

        public void DeleteComment(int id)
        {
            var comment = _context.Comments.Find(id);
            if (comment != null) {
                _context.Comments.Remove(comment);
            }
            else
            {
                throw new Exception("Yorum Bulunamadı");
            }
                
            
        }

        public IEnumerable<Comment> GetAllComments()
        {
            return _context.Comments.ToList();
        }
    }
}

using Entites.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories.Contracts
{
    public interface ICommentRepository
    {
        void Add(Comment comment);
        IEnumerable<Comment> GetAllComments();
        void DeleteComment(int id);
    }
}

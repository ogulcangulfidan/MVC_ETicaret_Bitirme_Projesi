using Entites.DTO;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Contracts
{
    public interface IAuthService
    {
        public IEnumerable<IdentityRole> Roles { get;}
        public IEnumerable<IdentityUser> GetAllUser();
        Task<IdentityResult> CreateUser(UserDtoForCreation userDtoForCreation);
    }
}

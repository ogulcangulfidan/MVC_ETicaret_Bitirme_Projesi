using AutoMapper;
using Entites.DTO;
using Microsoft.AspNetCore.Identity;
using Services.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class AuthService : IAuthService
    {
        private readonly RoleManager<IdentityRole> _rolemanager;
        private readonly UserManager<IdentityUser> _usermanager;
        private readonly IMapper _mapper;
        public AuthService(RoleManager<IdentityRole> rolemanager, UserManager<IdentityUser> usermanager,IMapper mapper)
        {
            _rolemanager = rolemanager;
            _usermanager = usermanager;
            _mapper = mapper;
        }

        public IEnumerable<IdentityRole> Roles=>_rolemanager.Roles;

        public async Task<IdentityResult> CreateUser(UserDtoForCreation userDtoForCreation)
        {
            var user = _mapper.Map<IdentityUser>(userDtoForCreation);
            var result = await _usermanager.CreateAsync(user, userDtoForCreation.Password);
            if (!result.Succeeded)
            {
                throw new Exception("Kullanıcı oluşurken hata oluştu");
            }

            if (userDtoForCreation.Roles.Count > 0)
            {
                var roleresult = await _usermanager.AddToRolesAsync(user,userDtoForCreation.Roles);
                if (!roleresult.Succeeded)
                {
                    throw new Exception("Rol oluşurken hata oluştu");
                }
            }

            return result;
        }

        public IEnumerable<IdentityUser> GetAllUser()
        {
            return _usermanager.Users.ToList();
        }
    }
}

using Skill_Platform.DAL.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace Skill_Platform.BLL.Service
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repo;
        public UserService(IUserRepository repo)
        {
            _repo = repo;
        }
    }
}

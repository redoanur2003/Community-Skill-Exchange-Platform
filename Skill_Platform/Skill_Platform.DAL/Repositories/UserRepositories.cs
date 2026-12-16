using Skill_Platform.DAL.EF;
using System;
using System.Collections.Generic;
using System.Text;

namespace Skill_Platform.DAL.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly PlatformDbContext _context;
        public UserRepository(PlatformDbContext context)
        {
            _context = context;
        }
        //Call the function You create at IUserRepositories and do the oparetion

    }
}

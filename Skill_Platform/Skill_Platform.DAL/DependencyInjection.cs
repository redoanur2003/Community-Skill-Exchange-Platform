using Microsoft.Extensions.DependencyInjection;
using Skill_Platform.DAL.EF;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using Skill_Platform.DAL.Repositories;

namespace Skill_Platform.DAL
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddDataAccess(this IServiceCollection services, string connectionString)
        {
            services.AddDbContext<PlatformDbContext>(o => o.UseSqlServer(connectionString));
            services.AddScoped<IUserRepository,UserRepository >();
            return services;
        }
    }
}

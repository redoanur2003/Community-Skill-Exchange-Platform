using Microsoft.Extensions.DependencyInjection;
using Skill_Platform.BLL.Service;
using Skill_Platform.DAL;
using System;
using System.Collections.Generic;
using System.Text;

namespace Skill_Platform.BLL
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddBusinessLogic(this IServiceCollection services, string connectionString)
        {
            services.AddDataAccess(connectionString);   // BLL wires up the DAL
            services.AddScoped<IUserService, UserService>();
            return services;
        }
    }
}

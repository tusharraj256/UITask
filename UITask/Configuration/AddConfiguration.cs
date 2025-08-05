using Microsoft.Extensions.Hosting;
using System.ComponentModel.Design;
using UI.DAL.Interface;
using UI.DAL.Repository;

namespace UITask.Configuration
{
    public static class AddConfiguration
    {
        public static void ServiceConfiguration(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<IUserRepository, UserRepositry>();
        }
    }
}

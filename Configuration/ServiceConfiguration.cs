using Microsoft.Extensions.DependencyInjection;

namespace UserManagementAPI.Configuration
{
    public static class ServiceConfiguration
    {
        public static void ConfigureServices(this IServiceCollection services)
        {
            services.AddControllers();
            services.AddEndpointsApiExplorer();
        }
    }
}

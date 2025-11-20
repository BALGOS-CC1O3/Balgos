using Framework;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace BalgosWpf.HostBuilders
{
    public static class AddDbContextHostBuilderExtensions
    {
        public static IHostBuilder AddDbContext(this IHostBuilder hostBuilder)
        {
            hostBuilder.ConfigureServices((context, services) =>
            {
                var connectionString = context.Configuration.GetConnectionString("DefaultConnection");
                
                services.AddSingleton(new BalgosDbContextFactory(connectionString!));
                
                services.AddDbContext<BalgosDbContext>(options =>
                {
                    options.UseSqlServer(connectionString);
                });
            });

            return hostBuilder;
        }
    }
}

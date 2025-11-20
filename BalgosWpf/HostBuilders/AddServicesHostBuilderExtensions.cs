using Domain.Commands;
using Domain.Queries;
using Framework.Commands;
using Framework.Queries;
using BalgosWpf.Stores;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace BalgosWpf.HostBuilders
{
    public static class AddServicesHostBuilderExtensions
    {
        public static IHostBuilder AddServices(this IHostBuilder hostBuilder)
        {
            hostBuilder.ConfigureServices(services =>
            {
                services.AddSingleton<DataItemStore>();
                
                services.AddTransient<ICommandBase<(string, string)>, CreateDataItemDbCommand>();
                services.AddTransient<ICommandBase<(int, string, string)>, UpdateDataItemDbCommand>();
                services.AddTransient<ICommandBase<int>, DeleteDataItemDbCommand>();
                services.AddTransient<IQueryBase<System.Collections.Generic.IEnumerable<Domain.Models.DataItem>>, GetAllDataItemsDbQuery>();
            });

            return hostBuilder;
        }
    }
}

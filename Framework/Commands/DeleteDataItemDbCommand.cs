using Domain.Commands;
using Microsoft.EntityFrameworkCore;

namespace Framework.Commands
{
    public class DeleteDataItemDbCommand : ICommandBase<int>
    {
        private readonly BalgosDbContextFactory _contextFactory;

        public DeleteDataItemDbCommand(BalgosDbContextFactory contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public async Task Execute(int parameter)
        {
            using var context = _contextFactory.CreateDbContext();
            
            var dataItem = await context.DataItems.FirstOrDefaultAsync(d => d.Id == parameter);
            
            if (dataItem != null)
            {
                context.DataItems.Remove(dataItem);
                await context.SaveChangesAsync();
            }
        }
    }
}

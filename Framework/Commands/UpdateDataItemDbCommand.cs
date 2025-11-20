using Domain.Commands;
using Microsoft.EntityFrameworkCore;

namespace Framework.Commands
{
    public class UpdateDataItemDbCommand : ICommandBase<(int Id, string Name, string Description)>
    {
        private readonly BalgosDbContextFactory _contextFactory;

        public UpdateDataItemDbCommand(BalgosDbContextFactory contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public async Task Execute((int Id, string Name, string Description) parameter)
        {
            using var context = _contextFactory.CreateDbContext();
            
            var dataItem = await context.DataItems.FirstOrDefaultAsync(d => d.Id == parameter.Id);
            
            if (dataItem != null)
            {
                dataItem.Name = parameter.Name;
                dataItem.Description = parameter.Description;
                await context.SaveChangesAsync();
            }
        }
    }
}

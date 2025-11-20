using Domain.Commands;
using Framework.DTOs;

namespace Framework.Commands
{
    public class CreateDataItemDbCommand : ICommandBase<(string Name, string Description)>
    {
        private readonly BalgosDbContextFactory _contextFactory;

        public CreateDataItemDbCommand(BalgosDbContextFactory contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public async Task Execute((string Name, string Description) parameter)
        {
            using var context = _contextFactory.CreateDbContext();
            
            var dataItem = new DataItemDto
            {
                Name = parameter.Name,
                Description = parameter.Description,
                CreatedDate = DateTime.Now
            };

            context.DataItems.Add(dataItem);
            await context.SaveChangesAsync();
        }
    }
}

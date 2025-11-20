using Domain.Models;
using Domain.Queries;
using Microsoft.EntityFrameworkCore;

namespace Framework.Queries
{
    public class GetAllDataItemsDbQuery : IQueryBase<IEnumerable<DataItem>>
    {
        private readonly BalgosDbContextFactory _contextFactory;

        public GetAllDataItemsDbQuery(BalgosDbContextFactory contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public async Task<IEnumerable<DataItem>> Execute()
        {
            using var context = _contextFactory.CreateDbContext();
            
            var dtos = await context.DataItems.ToListAsync();
            
            return dtos.Select(dto => new DataItem
            {
                Id = dto.Id,
                Name = dto.Name,
                Description = dto.Description,
                CreatedDate = dto.CreatedDate
            });
        }
    }
}

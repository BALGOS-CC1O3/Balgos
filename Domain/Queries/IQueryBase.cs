namespace Domain.Queries
{
    public interface IQueryBase<TResult>
    {
        Task<TResult> Execute();
    }
}

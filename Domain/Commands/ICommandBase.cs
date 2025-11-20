namespace Domain.Commands
{
    public interface ICommandBase<T>
    {
        Task Execute(T parameter);
    }
}

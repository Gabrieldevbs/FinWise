namespace FinWise.Domain.Repositories.User
{
    public interface IUserWriteOnlyRepository
    {
        Task Add(Entities.User User);
    }
}

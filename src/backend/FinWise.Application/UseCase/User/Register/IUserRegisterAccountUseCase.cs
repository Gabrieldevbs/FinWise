using FinWise.Communication.Requests;

namespace FinWise.Application.UseCase.User.Register
{
    public interface IUserRegisterAccountUseCase
    {
        public Task ExecuteRegisterAccount(RequestRegisterUserAccountJson Request);
    }
}

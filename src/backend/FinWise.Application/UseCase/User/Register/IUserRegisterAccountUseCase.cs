using FinWise.Communication.Requests;

namespace FinWise.Application.UseCase.User.Register
{
    public interface IUserRegisterAccountUseCase
    {
        public void ExecuteRegisterAccount(RequestRegisterUserAccountJson Request);
    }
}

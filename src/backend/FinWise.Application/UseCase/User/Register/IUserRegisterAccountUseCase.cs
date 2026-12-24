using FinWise.Communication.Requests;
using FinWise.Communication.Responses;

namespace FinWise.Application.UseCase.User.Register
{
    public interface IUserRegisterAccountUseCase
    {
        public Task<ResponseRegisteredUserJson> ExecuteRegisterAccount(RequestRegisterUserAccountJson Request);
    }
}

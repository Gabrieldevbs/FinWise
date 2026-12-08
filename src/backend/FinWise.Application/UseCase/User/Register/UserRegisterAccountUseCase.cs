using FinWise.Communication.Requests;

namespace FinWise.Application.UseCase.User.Register
{
    public class UserRegisterAccountUseCase
    {
        public void ExecuteRegisterAccount(RequestRegisterUserAccountJson Request)
        {
            /* Regra de negócio para registrar o usuário, como validações,
               persistência no banco de dados, etc. */

            var RegisterValidator = new UserRegisterAccountValidator(Request);
            var Result = RegisterValidator.Validate(Request);
        }
    }
}

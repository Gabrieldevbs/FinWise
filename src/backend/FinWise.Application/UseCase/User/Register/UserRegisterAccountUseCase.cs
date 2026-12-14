using FinWise.Communication.Requests;
using FinWise.Domain.Security.PasswordHashing;
using FinWise.Exception.ExceptionBase;
using Mapster;

namespace FinWise.Application.UseCase.User.Register
{
    public class UserRegisterAccountUseCase : IUserRegisterAccountUseCase
    {
        private readonly IPasswordHasher _passwordHasher;
        public UserRegisterAccountUseCase(IPasswordHasher passwordHasher)
        {
            _passwordHasher = passwordHasher;            
        }

        public void ExecuteRegisterAccount(RequestRegisterUserAccountJson Request)
        {
            ValidateAndThrowOnFailure(Request);

            var NewUser = Request.Adapt<Domain.Entities.Users>();

            NewUser.Password = _passwordHasher.HashPassword(Request.Password);

        }

        private void ValidateAndThrowOnFailure(RequestRegisterUserAccountJson Request)
        {
            /* Regra de negócio para registrar o usuário, como validações,
               persistência no banco de dados, etc. */

            var RegisterValidator = new UserRegisterAccountValidator(Request);
            var Result = RegisterValidator.Validate(Request);

            if (!Result.IsValid)
            {
                //Estou pegando todas as mensagens de erro de validação e armazenando em uma lista de strings para passar
                //como parâmetro para a exceção personalizada ErrorOnValidationException, que será lançada em caso de falha na validação.
                var MessageErrors = Result.Errors.Select(e => e.ErrorMessage).ToList();

                throw new ErrorOnValidationException(MessageErrors);
            }
        }
        }
}

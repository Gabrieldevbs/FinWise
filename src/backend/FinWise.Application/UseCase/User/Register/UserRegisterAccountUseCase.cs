using FinWise.Communication.Requests;
using FinWise.Communication.Responses;
using FinWise.Domain.Repositories;
using FinWise.Domain.Repositories.User;
using FinWise.Domain.Security.PasswordHashing;
using FinWise.Exception.ExceptionBase;
using Mapster;

namespace FinWise.Application.UseCase.User.Register
{
    public class UserRegisterAccountUseCase : IUserRegisterAccountUseCase
    {
        private readonly IPasswordHasher _passwordHasher;
        private readonly IUserWriteOnlyRepository _userWriteOnlyRepository;
        private readonly IUnitOfWork _unitOfWork;
        public UserRegisterAccountUseCase(IPasswordHasher passwordHasher,
            IUserWriteOnlyRepository UserWriteOnlyRepository,
            IUnitOfWork UnitOfWork)
        {
            _passwordHasher = passwordHasher;
            _userWriteOnlyRepository = UserWriteOnlyRepository;
            _unitOfWork = UnitOfWork;
        }

        public async Task<ResponseRegisteredUserJson> ExecuteRegisterAccount(RequestRegisterUserAccountJson Request)
        {
            ValidateAndThrowOnFailure(Request);

            var NewUser = Request.Adapt<Domain.Entities.User>();

            NewUser.Password = _passwordHasher.HashPassword(Request.Password);

            //Serve para persistir o usuário no banco de dados, chamando o método Add do repositório IUserWriteOnlyRepository.
            await _userWriteOnlyRepository.Add(NewUser);

            await _unitOfWork.Commit(); //Serve para salvar as alterações no banco de dados, chamando o método Commit do UnitOfWork.

            return new ResponseRegisteredUserJson
            {
                Name = NewUser.Name
            };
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

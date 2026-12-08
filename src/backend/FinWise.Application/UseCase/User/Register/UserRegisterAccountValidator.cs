using FinWise.Communication.Requests;
using FluentValidation;

namespace FinWise.Application.UseCase.User.Register
{
    public class UserRegisterAccountValidator : AbstractValidator<RequestRegisterUserAccountJson>
    {
        public UserRegisterAccountValidator(RequestRegisterUserAccountJson Request)
        {
            RuleFor(User => User.Name).NotEmpty().WithMessage("O campo Nome é obrigatório.");
            RuleFor(User => User.Email).NotEmpty().WithMessage("O campo Email é obrigatório.")
                .EmailAddress().WithMessage("O campo Email deve ser um endereço de email válido.");
            RuleFor(User => User.Password).NotEmpty().WithMessage("O campo Senha é obrigatório.")
                .MinimumLength(6).WithMessage("O campo Senha deve ter no mínimo 6 caracteres.");
        }
    }
}

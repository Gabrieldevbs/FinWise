using FinWise.Communication.Requests;
using FinWise.Domain.Extensions;
using FinWise.Exception;
using FluentValidation;

namespace FinWise.Application.UseCase.User.Register
{
    public class UserRegisterAccountValidator : AbstractValidator<RequestRegisterUserAccountJson>
    {
        public UserRegisterAccountValidator(RequestRegisterUserAccountJson Request)
        {
            RuleFor(User => User.Name).NotEmpty().WithMessage(ResourceMessagesException.VALIDATION_NAME_REQUIRED);
            RuleFor(User => User.Email).NotEmpty().WithMessage(ResourceMessagesException.VALIDATION_EMAIL_REQUIRED);
            RuleFor(User => User.Password).NotEmpty().WithMessage(ResourceMessagesException.VALIDATION_PASSWORD_REQUIRED)
                .MinimumLength(6).WithMessage(ResourceMessagesException.VALIDATION_MINIMUM_LENGTH_PASSWORD);
            When(User => User.Email.IsNotEmpty(), () =>
            {
                RuleFor(User => User.Email).EmailAddress().WithMessage(ResourceMessagesException.VALIDATION_EMAIL_VALID);
            });
        }
    }
}

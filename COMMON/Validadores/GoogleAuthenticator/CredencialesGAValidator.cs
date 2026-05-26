using COMMON.Modelos.GoogleAuthenticator;
using FluentValidation;

namespace COMMON.Validadores.GoogleAuthenticator
{
    public class CredencialesGAValidator : AbstractValidator<CredencialesGA>
    {
        public CredencialesGAValidator()
        {
            RuleFor(c => c.Usuario).NotEmpty().MinimumLength(4);
            RuleFor(c => c.Password).NotEmpty().MinimumLength(4);

        }
    }
}

using FinWise.Domain.Security.PasswordHashing;
using FinWise.Infra.Security.PasswordHashing;
using Microsoft.Extensions.DependencyInjection;

namespace FinWise.Infra
{
    public static class DependencyInjectionExtension
    {
        extension(IServiceCollection Services)
        {
            public void AddInfra()
            {
                // Adicione aqui as dependências do seu projeto, por exemplo:
                // Services.AddScoped<IMeuServico, MeuServico>();
                Services.AddScoped<IPasswordHasher, Argon2PasswordHasher>();

            }
        }
    }
}

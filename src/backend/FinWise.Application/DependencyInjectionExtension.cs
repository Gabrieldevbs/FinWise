using FinWise.Application.UseCase.User.Register;
using Microsoft.Extensions.DependencyInjection;

namespace FinWise.Application
{
    public static class DependencyInjectionExtension
    {
        //Usamos o Extension Method para adicionar as dependências
        //do projeto Application no container de injeção de dependência do ASP.NET Core.
        extension(IServiceCollection Services)
        {
            public void AddApplication()
            {
                // Adicione aqui as dependências do seu projeto, por exemplo:
                // Services.AddScoped<IMeuServico, MeuServico>();
                Services.AddScoped<IUserRegisterAccountUseCase, UserRegisterAccountUseCase>();


            }
        }
    }
}

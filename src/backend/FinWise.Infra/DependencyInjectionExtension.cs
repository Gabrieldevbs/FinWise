using FinWise.Domain.Repositories;
using FinWise.Domain.Repositories.User;
using FinWise.Domain.Security.PasswordHashing;
using FinWise.Infra.DataAccess;
using FinWise.Infra.DataAccess.Repositories;
using FinWise.Infra.Security.PasswordHashing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FinWise.Infra
{
    public static class DependencyInjectionExtension
    {
        extension(IServiceCollection Services)
        {
            public void AddInfra(IConfiguration Config)
            {
                // Adicione aqui as dependências do seu projeto, por exemplo:
                // Services.AddScoped<IMeuServico, MeuServico>();
                Services.AddScoped<IPasswordHasher, Argon2PasswordHasher>();
                Services.AddScoped<IUserWriteOnlyRepository, UserRepository>();
                Services.AddScoped<IUserReadOnlyRepository, UserRepository>();
                Services.AddScoped<IUnitOfWork, UnitOfWork>();
                
                var ConnectionString = Config.GetConnectionString("DbConnection")!;

                Services.AddDbContext<FinWiseDBContext>(options =>
                {
                    options.UseMySQL(ConnectionString);
                });

            }
        }
    }
}

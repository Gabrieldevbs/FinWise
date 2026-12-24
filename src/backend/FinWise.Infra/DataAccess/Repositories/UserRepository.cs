using FinWise.Domain.Entities;
using FinWise.Domain.Repositories.User;
using Microsoft.EntityFrameworkCore;

namespace FinWise.Infra.DataAccess.Repositories
{
    internal sealed class UserRepository : IUserWriteOnlyRepository, IUserReadOnlyRepository
    {
        private readonly FinWiseDBContext _dbContext;

        public UserRepository(FinWiseDBContext DbContext)
        {
            _dbContext = DbContext;
        }

        // Serve para adicionar um novo usuário no banco de dados,
        // utilizando o contexto do Entity Framework (_dbContext)
        // para adicionar o usuário na tabela Users e salvar as alterações no banco de dados.
        public async Task Add(User User)
        {
            await _dbContext.Users.AddAsync(User);
        }

        public async Task<bool> ExistActiveUserWithEmail(string Email)
        {
            return await _dbContext.Users.AnyAsync(user => user.IsActive && user.Email == Email);
        }
    }
}

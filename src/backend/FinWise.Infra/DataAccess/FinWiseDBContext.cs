using FinWise.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FinWise.Infra.DataAccess
{
    internal class FinWiseDBContext : DbContext
    {
        public FinWiseDBContext(DbContextOptions dbContextOptions) : base(dbContextOptions) { }

        public DbSet<User> Users { get; set; }
    }
}

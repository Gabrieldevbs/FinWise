using FinWise.Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace FinWise.Infra.DataAccess
{
    internal sealed class UnitOfWork: IUnitOfWork
    {
        private readonly FinWiseDBContext _dbContext;

        public UnitOfWork(FinWiseDBContext DbContext)
        {
            _dbContext = DbContext;
        }

        public async Task Commit()
        {
            await _dbContext.SaveChangesAsync();
        }
    }
}

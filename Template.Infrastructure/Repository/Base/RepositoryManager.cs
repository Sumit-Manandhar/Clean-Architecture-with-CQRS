using Microsoft.EntityFrameworkCore.Storage;
using Template.Application.Contracts.Persistence.Base;
using Template.Infrastructure.Persistance;

namespace Template.Infrastructure.Repository.Base
{
    public class RepositoryManager : IRepositoryManager
    {
        private readonly ApplicationDbContext _context;
        public RepositoryManager(ApplicationDbContext context)
        {
            _context = context;
        }
        #region generic functions
        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }
        public IDbContextTransaction BeginTran()
        {
            return _context.Database.BeginTransaction();
        }
        #endregion
        #region Services
        #endregion
    }
}

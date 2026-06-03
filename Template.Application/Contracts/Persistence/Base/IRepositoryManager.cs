using Microsoft.EntityFrameworkCore.Storage;

namespace Template.Application.Contracts.Persistence.Base
{
    public interface IRepositoryManager
    {
        Task SaveAsync();
        IDbContextTransaction BeginTran();

    }
}

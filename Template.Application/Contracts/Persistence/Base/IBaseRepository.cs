using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;
using Template.Domain.Entity.Base;

namespace Template.Application.Contracts.Persistence.Base
{
    public interface IBaseRepository<T> where T : EntityBase
    {
        Task<T> AddAsync(T entity);
        Task UpdateAsync(T entity);
        Task DeleteAsync(T entity);
        T FindById(Guid id);
        Task AddRangeAsync(IEnumerable<T> entities);
        Task UpdateRangeAsync(IEnumerable<T> entities);
        Task<IReadOnlyList<T>> GetAsync(Expression<Func<T, bool>> expression = null,
                                      Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null,
                                      List<Expression<Func<T, object>>> includes = null,
                                      bool trackChanges = true);
        IQueryable<T> FindAll(bool trackChanges);
    }
}

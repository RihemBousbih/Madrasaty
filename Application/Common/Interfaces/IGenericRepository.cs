using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

using MadrasatyBackend.Application.Common.Interfaces;


namespace MadrasatyBackend.Application.Common.Interfaces
{
    public interface IGenericRepository<T> where T : class
    {
        IQueryable<T> Query();

        Task<IEnumerable<T>> GetAllAsync();
        Task<T> GetByIdAsync(int id);
        Task<T> GetByKeyAsync(Expression<Func<T, bool>> predicate, Expression<Func<T, object>> sortCondition = null, bool isDesc = false);
        Task<T> CreateAsync(T entity, bool save = true);
        Task<int> CreateOrUpdateAsync(T entity, bool save = true);
        Task<bool> UpdateAsync(T entity);
        Task<bool> DeleteAsync(T entity, bool save = true);
        Task<int> SaveAsync();
        Task<int> CreateListAsync(List<T> entities, bool updateIfDoesNotExist = false);

        Task<IEnumerable<T>> GetAllAsync(int offset = 0, int count = 0, Expression<Func<T, object>> sortCondition = null);
        Task<IEnumerable<T>> GetAllIncludingAsync(
            int offset = 0,
            int count = 0,
            bool sortDesc = false,
            Expression<Func<T, object>> sortCondition = null,
            params Expression<Func<T, object>>[] includeProperties
        );
        Task<IEnumerable<T>> GetAllIncludingAsync(
            Expression<Func<T, bool>> predicate,
            int offset = 0,
            int count = 0,
            bool sortDesc = false,
            Expression<Func<T, object>> sortCondition = null,
            params Expression<Func<T, object>>[] includeProperties
        );
        Task<IEnumerable<T>> GetAllByKeyAsync(Expression<Func<T, bool>> predicate, int offset = 0, int count = 0);
        Task<T> GetByKeyIncludingAsync(
            Expression<Func<T, bool>> predicate,
            Expression<Func<T, object>> sortCondition = null,
            params Expression<Func<T, object>>[] includeChildren
        );
        Task<IEnumerable<T>> GetAllByKeyIncludingAsync(
            Expression<Func<T, bool>> predicate,
            int offset = 0,
            int count = 0,
            params Expression<Func<T, object>>[] includeProperties
        );

        Task<int> GetCountAsync(Expression<Func<T, bool>> where = null);

        Task<List<T>> CreateListAndReturnAsync(List<T> entities, bool updateIfDoesNotExist = false);

    }
}

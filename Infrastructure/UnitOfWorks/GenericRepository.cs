using MadrasatyBackend.Application.Common.Interfaces;
using MadrasatyBackend.Domain.Entities;
using MadrasatyBackend.Domain.Entities.Users;
using MadrasatyBackend.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using MadrasatyBackend.Application.Common.Interfaces;
using MadrasatyBackend.Infrastructure.UnitOfWorks;


namespace MadrasatyBackend.Infrastructure.UnitOfWork
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        private readonly MadrasatyBackendDbContext _context;
        private readonly DbSet<T> _dbSet;

        public GenericRepository(MadrasatyBackendDbContext context)
        {
            _context = context;
            _dbSet = _context.Set<T>();
        }

        public IQueryable<T> Query()
        {
            return _dbSet.AsQueryable();
        }


        public async Task<IEnumerable<T>> GetAllAsync() => await _dbSet.AsNoTracking().ToListAsync();

        public async Task<T> GetByIdAsync(int id) => await _dbSet.FindAsync(id);

        public async Task<T> CreateAsync(T entity, bool save = true)
        {
            if (entity == null) return null;

            await _dbSet.AddAsync(entity);
            if (save) await SaveAsync();
            return entity;
        }

        public async Task<int> CreateOrUpdateAsync(T entity, bool save = true)
        {
            if (_context.Entry(entity).State == EntityState.Detached)
                _dbSet.Update(entity);
            else
                _context.Entry(entity).State = EntityState.Added;

            return save ? await SaveAsync() : 0;
        }

        public async Task<bool> UpdateAsync(T entity)
        {
            if (_context.Entry(entity).State == EntityState.Detached)
                _dbSet.Attach(entity);
            _context.Entry(entity).State = EntityState.Modified;

            return await SaveAsync() > 0;
        }

        public async Task<bool> DeleteAsync(T entity, bool save = true)
        {
            if (_context.Entry(entity).State == EntityState.Detached)
                _dbSet.Attach(entity);

            _dbSet.Remove(entity);
            return save ? await SaveAsync() > 0 : true;
        }

        public async Task<int> SaveAsync()
        {
            try { return await _context.SaveChangesAsync(); }
            catch (Exception e)
            {
                Console.WriteLine(e);
                return 0;
            }
        }

        public async Task<int> CreateListAsync(List<T> entities, bool updateIfDoesNotExist = false)
        {
            foreach (var entity in entities)
            {
                if (updateIfDoesNotExist)
                    await CreateOrUpdateAsync(entity, false);
                else
                    await CreateAsync(entity, false);
            }

            return await SaveAsync();
        }

        public async Task<T> GetByKeyAsync(Expression<Func<T, bool>> predicate,
                                           Expression<Func<T, object>> sortCondition = null, bool isDesc = false)
        {
            var query = _dbSet.AsNoTracking().Where(predicate);
            if (sortCondition != null)
                query = isDesc ? query.OrderByDescending(sortCondition) : query.OrderBy(sortCondition);
            return await query.FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<T>> GetAllAsync(int offset = 0, int count = 0, Expression<Func<T, object>> sortCondition = null)
        {
            var query = _dbSet.AsNoTracking();
            if (sortCondition != null)
                query = query.OrderBy(sortCondition);

            if (count > 0)
                query = query.Skip(offset).Take(count);

            return await query.ToListAsync();
        }

        public async Task<IEnumerable<T>> GetAllByKeyAsync(Expression<Func<T, bool>> predicate, int offset = 0, int count = 0)
        {
            var query = _dbSet.AsNoTracking().Where(predicate).Skip(offset);
            if (count > 0) query = query.Take(count);
            return await query.ToListAsync();
        }

        public async Task<IEnumerable<T>> GetAllIncludingAsync(
            int offset = 0, int count = 0, bool sortDesc = false,
            Expression<Func<T, object>> sortCondition = null,
            params Expression<Func<T, object>>[] includeProperties)
        {
            var query = ApplyIncludes(_dbSet.AsNoTracking(), includeProperties);
            if (sortCondition != null)
                query = sortDesc ? query.OrderByDescending(sortCondition) : query.OrderBy(sortCondition);

            if (count > 0) query = query.Skip(offset).Take(count);
            return await query.ToListAsync();
        }

        public async Task<IEnumerable<T>> GetAllIncludingAsync(
            Expression<Func<T, bool>> predicate,
            int offset = 0, int count = 0, bool sortDesc = false,
            Expression<Func<T, object>> sortCondition = null,
            params Expression<Func<T, object>>[] includeProperties)
        {
            var query = ApplyIncludes(_dbSet.AsNoTracking(), includeProperties).Where(predicate);
            if (sortCondition != null)
                query = sortDesc ? query.OrderByDescending(sortCondition) : query.OrderBy(sortCondition);

            if (count > 0) query = query.Skip(offset).Take(count);
            return await query.ToListAsync();
        }

        public async Task<T> GetByKeyIncludingAsync(
            Expression<Func<T, bool>> predicate,
            Expression<Func<T, object>> sortCondition = null,
            params Expression<Func<T, object>>[] includeChildren)
        {
            var query = ApplyIncludes(_dbSet.AsNoTracking(), includeChildren).Where(predicate);
            if (sortCondition != null) query = query.OrderBy(sortCondition);
            return await query.FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<T>> GetAllByKeyIncludingAsync(
            Expression<Func<T, bool>> predicate,
            int offset = 0, int count = 0,
            params Expression<Func<T, object>>[] includeProperties)
        {
            var query = ApplyIncludes(_dbSet.AsNoTracking(), includeProperties).Where(predicate);
            if (count > 0) query = query.Skip(offset).Take(count);
            return await query.ToListAsync();
        }

        public async Task<int> GetCountAsync(Expression<Func<T, bool>> where = null)
        {
            return where != null ? await _dbSet.CountAsync(where) : await _dbSet.CountAsync();
        }



        public async Task<List<T>> CreateListAndReturnAsync(List<T> entities, bool updateIfDoesNotExist = false)
        {
            if (entities == null || entities.Count == 0)
                return new List<T>();

            await _context.Set<T>().AddRangeAsync(entities);
            await _context.SaveChangesAsync();

            return entities;
        }


        private IQueryable<T> ApplyIncludes(IQueryable<T> query, params Expression<Func<T, object>>[] includes)
        {
            return includes.Aggregate(query, (current, include) => current.Include(include));
        }
    }
}

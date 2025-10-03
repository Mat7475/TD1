using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TD1.Models.Repository;

namespace TD1.Models.DataManager
{
    public abstract class BaseManager<T> : IDataRepository<T> where T : class
    {
        protected readonly DbContext _context;
        protected readonly DbSet<T> _dbSet;

        protected BaseManager(DbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _dbSet = _context.Set<T>();
        }

        public abstract Task<ActionResult<IEnumerable<T>>> GetAllAsync();
     

        public virtual async Task<ActionResult<T?>> GetByIdAsync(int id)
        {
            return await _dbSet.FindAsync(id);
        }

        public virtual async Task AddAsync(T entity)
        {
            if (entity == null)
                throw new ArgumentNullException(nameof(entity));

            await _dbSet.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public virtual async Task UpdateAsync(T entityToUpdate, T entity)
        {
            if (entityToUpdate == null)
                throw new ArgumentNullException(nameof(entityToUpdate));
            if (entity == null)
                throw new ArgumentNullException(nameof(entity));

            _dbSet.Attach(entityToUpdate);
            _context.Entry(entityToUpdate).CurrentValues.SetValues(entity);
            await _context.SaveChangesAsync();
        }

        public virtual async Task DeleteAsync(T entity)
        {
            if (entity == null)
                throw new ArgumentNullException(nameof(entity));

            _dbSet.Remove(entity);
            await _context.SaveChangesAsync();
        }

        public abstract Task<ActionResult<T>> GetByStringAsync(string str);
    }
}
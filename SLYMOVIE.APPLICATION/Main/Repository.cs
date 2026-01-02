using Microsoft.EntityFrameworkCore;
using SLYMOVIE.CORE.Interfaces.Movie;
using SLYMOVIE.INFRASTRACTURE;

namespace SLYMOVIE.APPLICATION.Main
{
    public class Repository<T> : IRepository<T> where T : class
    {
        protected readonly SylmovieContext _context;
        protected readonly DbSet<T> _dbSet;

        public Repository(SylmovieContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }

        public async Task<IEnumerable<T>> GetAllAsync()
            => await _dbSet.ToListAsync();

        public async Task<T?> GetByIdAsync(int id)
            => await _dbSet.FindAsync(id);

        public async Task AddAsync(T entity)
            => await _dbSet.AddAsync(entity);

        public void Update(T entity)
            => _dbSet.Update(entity);

        public void Remove(T entity)
            => _dbSet.Remove(entity);
        public IQueryable<T> Queryable()
            =>   _dbSet.AsQueryable();
        

    }
}

using SLYMOVIE.CORE;
using SLYMOVIE.CORE.Interfaces.Movie;
using SLYMOVIE.INFRASTRACTURE;

namespace SLYMOVIE.APPLICATION.Main
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly SylmovieContext _context;

        public IRepository<Genere> Generes { get; }
        public IRepository<Movie> Movies { get; }
        public IRepository<MovieTag> MovieTags { get; }
        public IRepository<Subscribe> Subscribes { get; }
        public IRepository<Tag> Tags { get; }
        public IRepository<User> Users { get; }
        public IRepository<UserSubscribe> UserSubscribes { get; }

        public UnitOfWork(SylmovieContext context)
        {
            _context = context;

            Generes = new Repository<Genere>(_context);
            Movies = new Repository<Movie>(_context);
            MovieTags = new Repository<MovieTag>(_context);
            Subscribes = new Repository<Subscribe>(_context);
            Tags = new Repository<Tag>(_context);
            Users = new Repository<User>(_context);
            UserSubscribes = new Repository<UserSubscribe>(_context);
        }

        public async Task<int> CompleteAsync()
            => await _context.SaveChangesAsync();

        public void Dispose()
            => _context.Dispose();
    }

}

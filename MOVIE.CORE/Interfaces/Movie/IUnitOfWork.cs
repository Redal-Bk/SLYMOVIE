namespace SLYMOVIE.CORE.Interfaces.Movie
{
    public interface IUnitOfWork : IDisposable
    {
        IRepository<Genere> Generes { get; }
        IRepository<SLYMOVIE.CORE.Movie> Movies { get; }
        IRepository<MovieTag> MovieTags { get; }
        IRepository<Subscribe> Subscribes { get; }
        IRepository<Tag> Tags { get; }
        IRepository<User> Users { get; }
        IRepository<UserSubscribe> UserSubscribes { get; }

        Task<int> CompleteAsync();
    }


}

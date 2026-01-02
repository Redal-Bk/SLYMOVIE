namespace SLYMOVIE.CORE;

public partial class Genere
{
    public int Id { get; set; }

    public string? Title { get; set; }

    public virtual ICollection<Movie> Movies { get; set; } = new List<Movie>();
}

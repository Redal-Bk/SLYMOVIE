namespace SLYMOVIE.CORE;

public partial class Movie
{
    public int Id { get; set; }

    public string? Title { get; set; }

    public int? GenerId { get; set; }

    public decimal? Imdbscore { get; set; }

    public decimal? Slymoivescore { get; set; }

    public string? Product { get; set; }

    public string? FirstActor { get; set; }

    public string? SecondActor { get; set; }

    public string? ThirdActor { get; set; }

    public string? Description { get; set; }

    public DateTime? RealeseDate { get; set; }

    public virtual Genere? Gener { get; set; }

    public virtual ICollection<MovieTag> MovieTags { get; set; } = new List<MovieTag>();
}

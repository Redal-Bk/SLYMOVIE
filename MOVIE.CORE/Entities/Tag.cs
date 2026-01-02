namespace SLYMOVIE.CORE;

public partial class Tag
{
    public int Id { get; set; }

    public string? Title { get; set; }

    public virtual ICollection<MovieTag> MovieTags { get; set; } = new List<MovieTag>();
}

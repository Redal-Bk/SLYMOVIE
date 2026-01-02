namespace SLYMOVIE.CORE;

public partial class MovieTag
{
    public int Id { get; set; }

    public int? MoiveId { get; set; }

    public int? TagId { get; set; }

    public virtual Movie? Moive { get; set; }

    public virtual Tag? Tag { get; set; }
}

namespace SLYMOVIE.CORE;

public partial class Subscribe
{
    public int Id { get; set; }

    public string? Title { get; set; }

    public decimal? Price { get; set; }

    public int? DuritionDate { get; set; }

    public virtual ICollection<UserSubscribe> UserSubscribes { get; set; } = new List<UserSubscribe>();
}

namespace SLYMOVIE.CORE;

public partial class User
{
    public Guid Id { get; set; }

    public string? Username { get; set; }

    public string? Phone { get; set; }

    public string? AvatarImage { get; set; }

    public bool Subscribition { get; set; }

    public string? Provider { get; set; }

    public virtual ICollection<UserSubscribe> UserSubscribes { get; set; } = new List<UserSubscribe>();
}

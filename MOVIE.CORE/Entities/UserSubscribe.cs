namespace SLYMOVIE.CORE;

public partial class UserSubscribe
{
    public int Id { get; set; }

    public Guid? UserId { get; set; }

    public int? SubscribeId { get; set; }

    public virtual Subscribe? Subscribe { get; set; }

    public virtual User? User { get; set; }
}

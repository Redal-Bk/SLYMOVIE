using Microsoft.EntityFrameworkCore;
using SLYMOVIE.CORE;

namespace SLYMOVIE.INFRASTRACTURE;

public partial class SylmovieContext : DbContext
{
    public SylmovieContext()
    {
    }

    public SylmovieContext(DbContextOptions<SylmovieContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Genere> Generes { get; set; }

    public virtual DbSet<Movie> Movies { get; set; }

    public virtual DbSet<MovieTag> MovieTags { get; set; }

    public virtual DbSet<Subscribe> Subscribes { get; set; }

    public virtual DbSet<Tag> Tags { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<UserSubscribe> UserSubscribes { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Genere>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Genere__3214EC076CB2F073");

            entity.ToTable("Genere");
        });

        modelBuilder.Entity<Movie>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__MOVIE__3214EC076EE2F5F0");

            entity.ToTable("MOVIE");

            entity.Property(e => e.Description).HasMaxLength(2000);
            entity.Property(e => e.FirstActor).HasMaxLength(200);
            entity.Property(e => e.Imdbscore)
                .HasColumnType("decimal(18, 0)")
                .HasColumnName("IMDBScore");
            entity.Property(e => e.Product).HasMaxLength(200);
            entity.Property(e => e.RealeseDate).HasColumnType("datetime");
            entity.Property(e => e.SecondActor).HasMaxLength(200);
            entity.Property(e => e.Slymoivescore)
                .HasColumnType("decimal(18, 0)")
                .HasColumnName("SLYMOIVEScore");
            entity.Property(e => e.ThirdActor).HasMaxLength(200);
            entity.Property(e => e.Title).HasMaxLength(200);

            entity.HasOne(d => d.Gener).WithMany(p => p.Movies)
                .HasForeignKey(d => d.GenerId)
                .HasConstraintName("FK__MOVIE__GenerId__5165187F");
        });

        modelBuilder.Entity<MovieTag>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__MovieTag__3214EC07D057E3E0");

            entity.HasOne(d => d.Moive).WithMany(p => p.MovieTags)
                .HasForeignKey(d => d.MoiveId)
                .HasConstraintName("FK__MovieTags__Moive__5535A963");

            entity.HasOne(d => d.Tag).WithMany(p => p.MovieTags)
                .HasForeignKey(d => d.TagId)
                .HasConstraintName("FK__MovieTags__TagId__5629CD9C");
        });

        modelBuilder.Entity<Subscribe>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Subscrib__3214EC077C714917");

            entity.ToTable("Subscribe");

            entity.Property(e => e.Price).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.Title).HasMaxLength(50);
        });

        modelBuilder.Entity<Tag>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__TAGS__3214EC0700E0CA15");

            entity.ToTable("TAGS");

            entity.Property(e => e.Title).HasMaxLength(200);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Users__3214EC0766087A0E");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.AvatarImage).HasMaxLength(500);
            entity.Property(e => e.Phone).HasMaxLength(11);
            entity.Property(e => e.Provider).HasMaxLength(50);
            entity.Property(e => e.Username).HasMaxLength(200);
        });

        modelBuilder.Entity<UserSubscribe>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__UserSubs__3214EC073AFA09F0");

            entity.ToTable("UserSubscribe");

            entity.HasOne(d => d.Subscribe).WithMany(p => p.UserSubscribes)
                .HasForeignKey(d => d.SubscribeId)
                .HasConstraintName("FK__UserSubsc__Subsc__5EBF139D");

            entity.HasOne(d => d.User).WithMany(p => p.UserSubscribes)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK__UserSubsc__UserI__5DCAEF64");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}

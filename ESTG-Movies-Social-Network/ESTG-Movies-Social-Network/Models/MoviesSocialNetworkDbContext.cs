using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace ESTG_Movies_Social_Network.Models;

public partial class MoviesSocialNetworkDbContext : DbContext
{
    public MoviesSocialNetworkDbContext()
    {
    }

    public MoviesSocialNetworkDbContext(DbContextOptions<MoviesSocialNetworkDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Comment> Comments { get; set; }

    public virtual DbSet<Discussion> Discussions { get; set; }

    public virtual DbSet<List> Lists { get; set; }

    public virtual DbSet<MoviesList> MoviesLists { get; set; }

    public virtual DbSet<Rating> Ratings { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Comment>(entity =>
        {
            entity.HasKey(e => e.CommentId).HasName("PK__Comments__C3B4DFAAB849F575");

            entity.HasIndex(e => e.FkCommentId, "IX_Comments_FkCommentID");

            entity.HasIndex(e => e.FkIdDiscussion, "IX_Comments_FkIdDiscussion");

            entity.Property(e => e.CommentId).HasColumnName("CommentID");
            entity.Property(e => e.CommentText).HasColumnType("text");
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.FkCommentId).HasColumnName("FkCommentID");
            entity.Property(e => e.TmdbMovieId).HasColumnName("TMDbMovieID");
            entity.Property(e => e.UserIdfk).HasColumnName("UserIDFk");

            entity.HasOne(d => d.FkComment).WithMany(p => p.InverseFkComment)
                .HasForeignKey(d => d.FkCommentId)
                .HasConstraintName("FK__Comments__FkComm__4222D4EF");
        });

        modelBuilder.Entity<Discussion>(entity =>
        {
            entity.HasKey(e => e.DiscussionId).HasName("PK__Discussi__7E8E39C0564DD676");

            entity.ToTable("Discussion");

            entity.HasIndex(e => e.DiscussionIdFk, "IX_Discussion_DiscussionIdFk");

            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.DiscussionText).HasColumnType("text");
            entity.Property(e => e.TmdbMovieId).HasColumnName("TMDbMovieID");
            entity.Property(e => e.UserIdfk).HasColumnName("UserIDFk");

            entity.HasOne(d => d.DiscussionIdFkNavigation).WithMany(p => p.InverseDiscussionIdFkNavigation)
                .HasForeignKey(d => d.DiscussionIdFk)
                .HasConstraintName("FK_Discussion_Discussion");
        });

        modelBuilder.Entity<List>(entity =>
        {
            entity.HasKey(e => e.ListId).HasName("PK__List__E3832865DCF57018");

            entity.ToTable("List");

            entity.Property(e => e.IsPublic).HasDefaultValue(false);
            entity.Property(e => e.ListId).HasColumnName("ListID");
            entity.Property(e => e.ListName)
                .HasMaxLength(25)
                .IsUnicode(false);
            entity.Property(e => e.UserIdfk).HasColumnName("UserIDFk");
            entity.Property(e => e.UserName)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<MoviesList>(entity =>
        {
            entity.HasKey(e => e.MovieListId).HasName("PK__MoviesLi__EC4E07ACC66A8B9E");

            entity.ToTable("MoviesList");

            entity.Property(e => e.MovieListId).HasColumnName("MovieListID");
            entity.Property(e => e.TmdbMovieId).HasColumnName("TMDbMovieID");
            entity.Property(e => e.UserIdfk).HasColumnName("UserIDFk");
            entity.Property(e => e.UserName)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.HasOne(d => d.ListIdFkNavigation).WithMany(p => p.MoviesLists)
                .HasForeignKey(d => d.ListIdFk)
                .HasConstraintName("FK__MoviesLis__ListI__628FA481");
        });

        modelBuilder.Entity<Rating>(entity =>
        {
            entity.HasKey(e => e.RatingId).HasName("PK__Ratings__FCCDF85CA553DE9A");

            entity.Property(e => e.RatingId)
                .ValueGeneratedNever()
                .HasColumnName("RatingID");
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Rating1).HasColumnName("Rating");
            entity.Property(e => e.TmdbMovieIdfk).HasColumnName("TMDbMovieIDFk");
            entity.Property(e => e.UserIdfk).HasColumnName("UserIDFk");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}

using System;
using System.Collections.Generic;

namespace ESTG_Movies_Social_Network.Models;

public partial class Comment
{
    public int CommentId { get; set; }

    public int? FkCommentId { get; set; }

    public int? FkIdDiscussion { get; set; }

    public Guid? UserIdfk { get; set; }

    public int? TmdbMovieId { get; set; }

    public string? CommentText { get; set; }

    public DateTime? CreatedDate { get; set; }

    public string? UserName { get; set; }

    public int? Rating { get; set; }

    public virtual Comment? FkComment { get; set; }

    public virtual ICollection<Comment> InverseFkComment { get; set; } = new List<Comment>();
}

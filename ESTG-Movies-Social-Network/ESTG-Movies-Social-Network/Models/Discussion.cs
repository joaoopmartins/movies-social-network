using System;
using System.Collections.Generic;

namespace ESTG_Movies_Social_Network.Models;

public partial class Discussion
{
    public int DiscussionId { get; set; }

    public int TmdbMovieId { get; set; }

    public string? DiscussionText { get; set; }

    public Guid? UserIdfk { get; set; }

    public DateTime? CreatedDate { get; set; }

    public int? DiscussionIdFk { get; set; }

    public string? UserName { get; set; }

    public virtual Discussion? DiscussionIdFkNavigation { get; set; }

    public virtual ICollection<Discussion> InverseDiscussionIdFkNavigation { get; set; } = new List<Discussion>();
}

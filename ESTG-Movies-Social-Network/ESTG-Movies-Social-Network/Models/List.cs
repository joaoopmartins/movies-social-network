using System;
using System.Collections.Generic;

namespace ESTG_Movies_Social_Network.Models;

public partial class List
{
    public int ListId { get; set; }

    public string? ListName { get; set; }

    public Guid? UserIdfk { get; set; }

    public string? UserName { get; set; }

    public bool IsPublic { get; set; }

    public virtual ICollection<MoviesList> MoviesLists { get; set; } = new List<MoviesList>();
}

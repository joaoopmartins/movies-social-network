using System;
using System.Collections.Generic;

namespace ESTG_Movies_Social_Network.Models;

public partial class MoviesList
{
    public int MovieListId { get; set; }

    public int? TmdbMovieId { get; set; }

    public int? ListIdFk { get; set; }

    public int? UserIdfk { get; set; }

    public string? UserName { get; set; }

    public virtual List? ListIdFkNavigation { get; set; }
}

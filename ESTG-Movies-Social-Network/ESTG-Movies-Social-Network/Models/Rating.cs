using System;
using System.Collections.Generic;

namespace ESTG_Movies_Social_Network.Models;

public partial class Rating
{
    public int RatingId { get; set; }

    public Guid? UserIdfk { get; set; }

    public int? TmdbMovieIdfk { get; set; }

    public int? Rating1 { get; set; }

    public DateTime? CreatedDate { get; set; }
}

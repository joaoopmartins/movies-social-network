namespace ESTG_Movies_Social_Network.Models
{
    public class MovieGenre
    {
        public int id { get; set; }
        public string name { get; set; }
    }

    public class Movie_Details
    {
        public int id { get; set; }
        public string name { get; set; }
        public string type { get; set; }
        public string key { get; set; }
        public string poster_path { get; set; }
        public decimal? budget { get; set; }
        public string homepage { get; set; }
        public string original_language { get; set; }
        public string overview { get; set; }
        public decimal? popularity { get; set; }
        public string logo_path { get; set; }
        public string release_date { get; set; }
        public decimal? revenue { get; set; }
        public int? runtime { get; set; }
        public string tagline { get; set; }
        public string title { get; set; }
        public decimal? vote_average { get; set; }
        public string site { get; set; }

        public List<MovieGenre> genres { get; set; }
    }
}

namespace ESTG_Movies_Social_Network.Models
{
    public class Class_Movie
    {
        public int id { get; set; }
        public string query { get; set; }
        public string original_language { get; set; }
        public string original_title { get; set; }
        public string overview { get; set; }
        public string poster_path { get; set; }
        public string release_date { get; set; }
        public string title { get; set; }
        public decimal vote_average { get; set; }
        public int vote_count { get; set; }
    }
}

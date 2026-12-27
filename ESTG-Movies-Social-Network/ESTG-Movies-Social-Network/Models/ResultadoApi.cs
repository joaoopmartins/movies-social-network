namespace ESTG_Movies_Social_Network.Models
{
    public class ResultadoApi
    {
        public List<Class_Movie> Results { get; set; }
        public List<Movie_Details> DetailsResults { get; set; }
        public List<Class_Trailers> TrailersResults { get; set; }
        public List <Persons> persons { get; set; }
    }
}

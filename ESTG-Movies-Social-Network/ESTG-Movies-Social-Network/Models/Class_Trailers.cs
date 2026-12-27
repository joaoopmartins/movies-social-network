namespace ESTG_Movies_Social_Network.Models
{
    public class Class_Trailers
    {
        public int id {  get; set; }
        public List<Results> results { get; set; }
    }
    
    public class Results
    {
        public string id { get; set; }
        public string type { get; set; }
        public string name { get; set; }
        public string key { get; set; }
        public string site { get; set; }
    }
}


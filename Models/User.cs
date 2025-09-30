namespace TournamentApp.Models
{
    public class User
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public DateTime BirthDate { get; set; }
        public char Gender { get; set; }
        public int Rating { get; set; }
    }
}

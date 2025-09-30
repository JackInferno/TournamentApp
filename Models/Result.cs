namespace TournamentApp.Models
{
    public class Result
    {
        public int Id { get; set; }
        public int TournamentId { get; set; }
        public int ParticipantId { get; set; }
        public int? Place { get; set; }
        public int? Points { get; set; }
    }
}

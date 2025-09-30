namespace TournamentApp.Models
{
    public class Match
    {
        public int Id { get; set; }
        public int TournamentId { get; set; }

        public int? Participant1Id { get; set; }
        public string Participant1Name { get; set; }

        public int? Participant2Id { get; set; }
        public string Participant2Name { get; set; }

        public string Score { get; set; }
        public DateTime? MatchDate { get; set; }
        public string Round { get; set; }

        public int? WinnerId { get; set; }

        public bool IsWinnerParticipant1 => WinnerId.HasValue && Participant1Id.HasValue && WinnerId == Participant1Id;
        public bool IsWinnerParticipant2 => WinnerId.HasValue && Participant2Id.HasValue && WinnerId == Participant2Id;

        public string WinnerName =>
            IsWinnerParticipant1 ? Participant1Name :
            IsWinnerParticipant2 ? Participant2Name :
            string.Empty;

        public string Status
        {
            get
            {
                if (WinnerId.HasValue && WinnerId > 0)
                    return "Завершено";

                if (MatchDate.HasValue && MatchDate <= DateTime.Now)
                    return "У процесі";

                return "Заплановано";
            }
        }
    }
}

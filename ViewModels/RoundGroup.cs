using TournamentApp.Models;

namespace TournamentApp.ViewModels
{
    public class RoundGroup
    {
        public string Round { get; set; }
        public List<Match> Matches { get; set; }
    }
}

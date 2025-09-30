using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TournamentApp.Models
{
    public class PlayerRatingViewModel
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public int OverallRating { get; set; }
        public int TournamentRating { get; set; }
    }
}

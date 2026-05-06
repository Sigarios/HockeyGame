using System.Collections.Generic;
using System.Drawing;

namespace HockeyGame2.Models
{
    public class Team
    {
        public string Name { get; set; }
        public Color UniformColor { get; set; }
        public List<Player> Members { get; set; }
        public int TotalScore { get; set; }

        public Team(string title, Color uniform)
        {
            Name = title;
            UniformColor = uniform;
            Members = new List<Player>();
            TotalScore = 0;
        }
    }
}

using System.Drawing;

namespace HockeyGame2.Models
{
    public class Player
    {
        public float X { get; set; }
        public float Y { get; set; }
        public float Radius { get; set; }
        public float Speed { get; set; }
        public Color Color { get; set; }
        public bool IsUserControlled { get; set; }
        public bool HasPuck { get; set; }
    }
}
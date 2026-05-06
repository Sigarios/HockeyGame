using System.Drawing;

namespace HockeyGame2.Models
{
    public class Goal
    {
        public Rectangle NetArea { get; set; }
        public bool IsHomeNet { get; set; }

        public Goal(int x, int y, int w, int h, bool isHome)
        {
            NetArea = new Rectangle(x, y, w, h);
            IsHomeNet = isHome;
        }

        public bool CheckIntersection(float puckX, float puckY)
        {
            return NetArea.Contains((int)puckX, (int)puckY);
        }
    }
}

using System.Drawing;

namespace HockeyGame2.Interfaces
{
    public interface ICollidable
    {
        RectangleF Bounds { get; }
        bool IsColliding(ICollidable target);
    }
}

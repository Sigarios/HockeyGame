using System;
using System.Collections.Generic;
using System.Drawing;
using HockeyGame2.Models;

namespace HockeyGame2.Engine
{
    public class PhysicsEngine
    {
        private Rectangle rink;
        private Rectangle netL;
        private Rectangle netR;

        public PhysicsEngine(Rectangle r, Rectangle nl, Rectangle nr)
        {
            rink = r;
            netL = nl;
            netR = nr;
        }

        public void EnforceBorders(List<Player> units)
        {
            foreach (var u in units)
            {
                if (u.X - u.Radius < rink.Left) u.X = rink.Left + u.Radius;
                if (u.X + u.Radius > rink.Right) u.X = rink.Right - u.Radius;
                if (u.Y - u.Radius < rink.Top) u.Y = rink.Top + u.Radius;
                if (u.Y + u.Radius > rink.Bottom) u.Y = rink.Bottom - u.Radius;
            }
        }

        public int SimulatePuck(Puck p)
        {
            p.X += p.VX;
            p.Y += p.VY;
            p.VX *= 0.985f;
            p.VY *= 0.985f;

            if (Math.Abs(p.VX) < 0.1f) p.VX = 0;
            if (Math.Abs(p.VY) < 0.1f) p.VY = 0;

            bool inLeft = p.Y >= netL.Top && p.Y <= netL.Bottom && (p.X - p.Radius <= rink.Left + 15);
            if (inLeft) return 2;

            bool inRight = p.Y >= netR.Top && p.Y <= netR.Bottom && (p.X + p.Radius >= rink.Right - 15);
            if (inRight) return 1;

            if (p.X - p.Radius <= rink.Left && !inLeft)
            {
                p.X = rink.Left + p.Radius + 2;
                p.VX = -p.VX;
            }
            else if (p.X + p.Radius >= rink.Right && !inRight)
            {
                p.X = rink.Right - p.Radius - 2;
                p.VX = -p.VX;
            }

            if (p.Y - p.Radius <= rink.Top)
            {
                p.Y = rink.Top + p.Radius + 2;
                p.VY = -p.VY;
            }
            else if (p.Y + p.Radius >= rink.Bottom)
            {
                p.Y = rink.Bottom - p.Radius - 2;
                p.VY = -p.VY;
            }

            return 0;
        }

        public void ResolveEntities(List<Player> objects)
        {
            for (int i = 0; i < objects.Count; i++)
            {
                for (int j = i + 1; j < objects.Count; j++)
                {
                    var o1 = objects[i];
                    var o2 = objects[j];
                    float dx = o1.X - o2.X;
                    float dy = o1.Y - o2.Y;
                    float d = (float)Math.Sqrt(dx * dx + dy * dy);
                    float min = o1.Radius + o2.Radius;

                    if (d < min && d > 0)
                    {
                        float push = (min - d) / 2f;
                        o1.X += (dx / d) * push;
                        o1.Y += (dy / d) * push;
                        o2.X -= (dx / d) * push;
                        o2.Y -= (dy / d) * push;
                    }
                }
            }
        }
    }
}
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using HockeyGame2.Models;
using HockeyGame2.Engine;

namespace HockeyGame2.Forms
{
    public class Controller
    {
        public List<Player> Roster { get; private set; }
        public Puck GamePuck { get; private set; }
        public int ScoreUser { get; private set; }
        public int ScoreAI { get; private set; }
        public int TicksRemaining { get; private set; }

        private PhysicsEngine dynamics;
        private Rectangle arena;

        public Controller(Rectangle a, Rectangle leftN, Rectangle rightN)
        {
            arena = a;
            dynamics = new PhysicsEngine(a, leftN, rightN);
            TicksRemaining = 10800;
            SetupMatch();
        }

        private void SetupMatch()
        {
            Roster = new List<Player>();
            for (int j = 0; j < 3; j++)
                Roster.Add(new Player { Radius = 16, Speed = 5.3f, Color = Color.DarkRed });

            for (int j = 0; j < 3; j++)
                Roster.Add(new Player { Radius = 16, Speed = 4.5f, Color = Color.DarkBlue });

            GamePuck = new Puck { Radius = 7 };
            ResetPositions();
        }

        private void ResetPositions()
        {
            GamePuck.X = arena.Left + arena.Width / 2;
            GamePuck.Y = arena.Top + arena.Height / 2;
            GamePuck.VX = 0;
            GamePuck.VY = 0;

            int redIndex = 0;
            int blueIndex = 0;

            foreach (var p in Roster)
            {
                p.HasPuck = false;
                if (p.Color == Color.DarkRed)
                {
                    p.X = arena.Left + 150;
                    p.Y = arena.Top + 120 + redIndex * 70;
                    p.IsUserControlled = redIndex == 0;
                    redIndex++;
                }
                else
                {
                    p.X = arena.Right - 150;
                    p.Y = arena.Top + 120 + blueIndex * 70;
                    p.IsUserControlled = false;
                    blueIndex++;
                }
            }
        }

        public void ProcessFrame(bool up, bool left, bool down, bool right)
        {
            if (TicksRemaining > 0) TicksRemaining--;

            var userActive = Roster.FirstOrDefault(p => p.IsUserControlled);
            if (userActive != null)
            {
                float moveX = 0, moveY = 0;
                if (left) moveX = -1;
                if (right) moveX = 1;
                if (up) moveY = -1;
                if (down) moveY = 1;

                if (moveX != 0 || moveY != 0)
                {
                    float mag = (float)Math.Sqrt(moveX * moveX + moveY * moveY);
                    userActive.X += (moveX / mag) * userActive.Speed;
                    userActive.Y += (moveY / mag) * userActive.Speed;
                }
            }

            RunBots();
            dynamics.ResolveEntities(Roster);
            dynamics.EnforceBorders(Roster);
            EvaluatePossession();

            var owner = Roster.FirstOrDefault(p => p.HasPuck);
            if (owner != null)
            {
                GamePuck.X = owner.X + (owner.Color == Color.DarkRed ? 18 : -18);
                GamePuck.Y = owner.Y;
            }
            else
            {
                int res = dynamics.SimulatePuck(GamePuck);
                if (res == 1) { ScoreUser++; ResetPositions(); }
                else if (res == 2) { ScoreAI++; ResetPositions(); }
            }
        }

        private void RunBots()
        {
            foreach (var bot in Roster.Where(p => !p.IsUserControlled))
            {
                float targetX, targetY;

                if (bot.HasPuck)
                {
                    targetX = bot.Color == Color.DarkBlue ? arena.Left : arena.Right;
                    targetY = arena.Top + arena.Height / 2;

                    float dx = targetX - bot.X;
                    float dy = targetY - bot.Y;
                    float dist = (float)Math.Sqrt(dx * dx + dy * dy);

                    if (dist < 280)
                    {
                        TriggerShot(bot, targetX, targetY, 20f);
                        continue;
                    }
                }
                else
                {
                    targetX = GamePuck.X;
                    targetY = GamePuck.Y;
                }

                float vx = targetX - bot.X;
                float vy = targetY - bot.Y;
                float d = (float)Math.Sqrt(vx * vx + vy * vy);

                if (d > 5)
                {
                    bot.X += (vx / d) * (bot.Speed * 0.7f);
                    bot.Y += (vy / d) * (bot.Speed * 0.7f);
                }
            }
        }

        private void EvaluatePossession()
        {
            bool busy = false;
            foreach (var unit in Roster)
            {
                float gapX = unit.X - GamePuck.X;
                float gapY = unit.Y - GamePuck.Y;
                if (Math.Sqrt(gapX * gapX + gapY * gapY) < unit.Radius + GamePuck.Radius + 3)
                {
                    if (!unit.HasPuck)
                    {
                        foreach (var a in Roster) a.HasPuck = false;
                        unit.HasPuck = true;

                        if (unit.Color == Color.DarkRed && !unit.IsUserControlled)
                        {
                            foreach (var r in Roster.Where(c => c.Color == Color.DarkRed)) r.IsUserControlled = false;
                            unit.IsUserControlled = true;
                        }
                        GamePuck.VX = 0; GamePuck.VY = 0;
                    }
                    busy = true; break;
                }
            }
            if (!busy) foreach (var u in Roster) u.HasPuck = false;
        }

        private void TriggerShot(Player actor, float tx, float ty, float power)
        {
            float dx = tx - actor.X;
            float dy = ty - actor.Y;
            float len = (float)Math.Sqrt(dx * dx + dy * dy);
            if (len > 0)
            {
                GamePuck.VX = (dx / len) * power;
                GamePuck.VY = (dy / len) * power;

                GamePuck.X = actor.X + (dx / len) * 35f;
                GamePuck.Y = actor.Y + (dy / len) * 35f;
                actor.HasPuck = false;
            }
        }

        public void ExecutePass(bool w, bool a, bool s, bool d)
        {
            var p = Roster.FirstOrDefault(x => x.IsUserControlled);
            if (p != null && p.HasPuck)
            {
                float fx = 0, fy = 0;
                if (a) fx = -1; if (d) fx = 1;
                if (w) fy = -1; if (s) fy = 1;
                if (fx == 0 && fy == 0) fx = p.Color == Color.DarkRed ? 1 : -1;

                TriggerShot(p, p.X + fx * 100, p.Y + fy * 100, 25f);
            }
        }
    }
}
using System.Drawing;
using HockeyGame2.Models;

namespace HockeyGame2.Data
{
    public static class PlayerGenerator
    {
        public static Player BuildAthlete(Color uniform)
        {
            return new Player { Radius = 16, Speed = 5.0f, Color = uniform };
        }
    }
}
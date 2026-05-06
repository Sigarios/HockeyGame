namespace HockeyGame2.Interfaces
{
    public interface IGameObject
    {
        float X { get; set; }
        float Y { get; set; }
        void UpdateState();
    }
}

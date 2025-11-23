namespace GameZone.Models
{
    public class GameDevice
    {
        public int GameId { get; set; }
        public int DeviceID { get; set; }

        public Game game { get; set; }

        public Device device { get; set; }
    }
}

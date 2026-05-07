namespace Park_Tracker.Models
{
    public class ParkingRecords
    {
        public int id { get; set; }

        public int vehicleid { get; set; }

        public int slotid { get; set; }

        public DateTime timein { get; set; }

        public DateTime? timeout { get; set; }
    }
}

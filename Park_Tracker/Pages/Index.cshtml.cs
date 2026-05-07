using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using MySql.Data.MySqlClient;
using Park_Tracker.Data;
using Park_Tracker.Models;


namespace ParkingTracker.Pages
{
    public class ParkingModel : PageModel
    {
        private readonly Db _db;

        public ParkingModel(Db db)
        {
            _db = db;
            Slots = new List<ParkingSlot>();
            Records = new List<RecordView>();
        }

        [BindProperty]
        public string PlateNumber { get; set; } = string.Empty;

        [BindProperty]
        public string OwnerName { get; set; } = string.Empty;

        [BindProperty]
        public int SlotId { get; set; }

        public List<ParkingSlot> Slots { get; set; }

        public List<RecordView> Records { get; set; }
        public class RecordView
        {
            public string Plate { get; set; } = string.Empty;

            public string Owner { get; set; } = string.Empty;

            public string Slot { get; set; } = string.Empty;

            public DateTime TimeIn { get; set; }
        }

        public void OnGet()
        {
            LoadData();
        }

        public IActionResult OnPost()
        {
            using var conn = _db.GetConnection();

            conn.Open();

            string vehicleQuery = "INSERT INTO vehicles(platenumber, ownername) VALUES(@plate, @owner)";
            MySqlCommand vehicleCmd = new MySqlCommand(vehicleQuery, conn);
            vehicleCmd.Parameters.AddWithValue("@plate", PlateNumber);
            vehicleCmd.Parameters.AddWithValue("@owner", OwnerName);
            vehicleCmd.ExecuteNonQuery();

            int vehicleId = (int)vehicleCmd.LastInsertedId;

            string recordQuery = "INSERT INTO parking_records(vehicleid, slotid, timein) VALUES(@vehicle, @slot, NOW())";

            MySqlCommand recordCmd = new MySqlCommand(recordQuery, conn);
            recordCmd.Parameters.AddWithValue("@vehicle", vehicleId);
            recordCmd.Parameters.AddWithValue("@slot", SlotId);
            recordCmd.ExecuteNonQuery();

            string slotQuery = "UPDATE parking_slots SET status='Occupied' WHERE id=@id";

            MySqlCommand slotCmd = new MySqlCommand(slotQuery, conn);
            slotCmd.Parameters.AddWithValue("@id", SlotId);
            slotCmd.ExecuteNonQuery();

            conn.Close();

            return RedirectToPage();
        }
        private void LoadData()
        {
            Slots = new List<ParkingSlot>();
            Records = new List<RecordView>();

            using var conn = _db.GetConnection();

            conn.Open();

            string slotQuery = "SELECT * FROM parking_slots WHERE status='Available'";

            MySqlCommand slotCmd = new MySqlCommand(slotQuery, conn);

            using var slotReader = slotCmd.ExecuteReader();

            while (slotReader.Read())
            {
                Slots.Add(new ParkingSlot
                {
                    id = Convert.ToInt32(slotReader["id"]),
                    slotnumber = slotReader["slotnumber"]?.ToString() ?? string.Empty,
                    status = slotReader["status"]?.ToString() ?? string.Empty
                });
            }

            slotReader.Close();

            string recordQuery = @"
                SELECT v.platenumber, v.ownername, s.slotnumber, r.timein
                FROM parking_records r
                JOIN vehicles v ON r.vehicleid = v.id
                JOIN parking_slots s ON r.slotid = s.id";

            MySqlCommand recordCmd = new MySqlCommand(recordQuery, conn);

            using var recordReader = recordCmd.ExecuteReader();

            while (recordReader.Read())
            {
                Records.Add(new RecordView
                {
                    Plate = recordReader["platenumber"]?.ToString() ?? string.Empty,
                    Owner = recordReader["ownername"]?.ToString() ?? string.Empty,
                    Slot = recordReader["slotnumber"]?.ToString() ?? string.Empty,
                    TimeIn = Convert.ToDateTime(recordReader["timein"])
                });
            }

            conn.Close();
        }
    }
}



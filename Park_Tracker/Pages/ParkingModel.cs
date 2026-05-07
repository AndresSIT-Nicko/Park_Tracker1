using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Park_Tracker.Pages
{
    public class ParkingModel : PageModel
    {
        public List<Slot> Slots { get; set; } = new List<Slot>();
        public List<Record> Records { get; set; } = new List<Record>();

        public void OnGet()
        {
            // Example data for demonstration
            Slots = new List<Slot>
            {
                new Slot { Id = 1, SlotNumber = "A1" },
                new Slot { Id = 2, SlotNumber = "A2" }
            };

            Records = new List<Record>
            {
                new Record { Plate = "ABC123", Owner = "John Doe", Slot = "A1", TimeIn = DateTime.Now }
            };
        }

        public void OnPost()
        {
            // Handle form submission logic here
        }
    }

    public class Slot
    {
        public int Id { get; set; }
        public string SlotNumber { get; set; } = string.Empty;
    }

    public class Record
    {
        public string Plate { get; set; } = string.Empty;
        public string Owner { get; set; } = string.Empty;
        public string Slot { get; set; } = string.Empty;
        public DateTime TimeIn { get; set; }
    }
}
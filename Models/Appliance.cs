namespace POG_Solar_ERP.Models
{
    public class Appliance
    {
        // Every database item needs a unique ID
        public int Id { get; set; }

        // The name of the item (e.g., "Ceiling Fan", "Freezer")
        public string Name { get; set; }

        // The power consumption
        public int Watts { get; set; }

        // How many of them does the client have?
        public int Quantity { get; set; }

        // How long will they run on the battery?
        public int HoursPerDay { get; set; }

        // This is a "calculated property" that does the math for us!
        public int TotalDailyEnergy => Watts * Quantity * HoursPerDay;
    }
}
using Microsoft.AspNetCore.Mvc;
using POG_Solar_ERP.Models;
using System.Linq; // Added this to make sure .ToList() works perfectly

namespace POG_Solar_ERP.Controllers
{
    public class HomeController : Controller
    {
        // The bridge to your SQLite Database
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        // --- STEP 1 UPDATE: THIS FETCHES THE DATA ---
        // This runs when the page first loads AND after you add an item
        public IActionResult Index()
        {
            // Get all saved appliances from the database
            var savedAppliances = _context.Appliances.ToList();

            // Hand the list of appliances over to the webpage (Index.cshtml)
            return View(savedAppliances);
        }

        // --- THE CATCHER'S MITT ---
        // This runs ONLY when your brother clicks "Add to Load"
        [HttpPost]
        public IActionResult AddAppliance(Appliance newAppliance)
        {
            // 1. Add the new item to the database
            _context.Appliances.Add(newAppliance);

            // 2. Save it permanently
            _context.SaveChanges();

            // 3. Refresh the page (which triggers the Index() method above to fetch the updated list!)
            return RedirectToAction("Index");
        }
    }
}
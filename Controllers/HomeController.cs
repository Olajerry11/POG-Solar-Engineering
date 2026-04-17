using Microsoft.AspNetCore.Mvc;
using POG_Solar_ERP.Models;
using System.Linq;

namespace POG_Solar_ERP.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var savedAppliances = _context.Appliances.ToList();
            return View(savedAppliances);
        }

        [HttpPost]
        public IActionResult AddAppliance(Appliance newAppliance)
        {
            _context.Appliances.Add(newAppliance);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult DeleteAppliance(int id)
        {
            var applianceToDelete = _context.Appliances.Find(id);
            if (applianceToDelete != null)
            {
                _context.Appliances.Remove(applianceToDelete);
                _context.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        // --- NEW: FETCH THE ITEM TO EDIT ---
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var appliance = _context.Appliances.Find(id);
            if (appliance == null) return NotFound();
            return View(appliance);
        }

        // --- NEW: SAVE THE EDITED ITEM ---
        [HttpPost]
        public IActionResult Edit(Appliance updatedAppliance)
        {
            _context.Appliances.Update(updatedAppliance);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
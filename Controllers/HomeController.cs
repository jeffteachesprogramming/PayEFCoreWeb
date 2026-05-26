using Microsoft.AspNetCore.Mvc;

namespace PayEFCoreWeb.Controllers
{
    /// <summary>
    /// Replaces frmNewStartup — lets the user choose an employee type
    /// and navigate to the Employee Manager.
    /// </summary>
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            ViewBag.EmployeeTypes = new[]
            {
                "Hourly", "PieceWorker", "Commission", "Salaried"
            };
            return View();
        }
    }
}

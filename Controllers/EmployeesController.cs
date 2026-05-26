using Microsoft.AspNetCore.Mvc;
using PayEFCoreWeb.Models;
using PayEFCoreWeb.Services;
using PayEFCoreWeb.ViewModels;

namespace PayEFCoreWeb.Controllers
{
    /// <summary>
    /// Replaces frmEmployeeManager.
    /// Handles List, Create, Edit, and Delete for all four employee types.
    /// </summary>
    public class EmployeesController : Controller
    {
        private readonly EmployeeService _employeeService;

        public EmployeesController(EmployeeService employeeService)
        {
            _employeeService = employeeService;
        }

        // ── INDEX — mirrors RefreshGrid() ────────────────────────────────────
        // GET /Employees?type=Hourly
        public IActionResult Index(string type = "Hourly")
        {
            var all = _employeeService.GetAllEmployees()
                .Where(e => e.GetType().Name
                    .StartsWith(type, StringComparison.OrdinalIgnoreCase))
                .ToList();

            var rows = all.Select(e => new EmployeeListRowViewModel
            {
                Id        = e.Id,
                FirstName = e.FirstName,
                LastName  = e.LastName,
                Type      = e.GetType().Name,
                GrossPay  = e.CalculateGrossPay(),
                Details   = BuildDetails(e)
            }).ToList();

            ViewBag.EmployeeType  = type;
            ViewBag.EmployeeTypes = new[]
                { "Hourly", "PieceWorker", "Commission", "Salaried" };

            return View(rows);
        }

        // ── CREATE GET — picks the correct form view ──────────────────────
        // GET /Employees/Create?type=Hourly
        public IActionResult Create(string type)
        {
            ViewBag.EmployeeType = type;
            return type switch
            {
                "Hourly"      => View("CreateHourly",      new HourlyEmployeeViewModel()),
                "PieceWorker" => View("CreatePieceWorker", new PieceWorkerEmployeeViewModel()),
                "Commission"  => View("CreateCommission",  new CommissionEmployeeViewModel()),
                "Salaried"    => View("CreateSalaried",    new SalariedEmployeeViewModel()),
                _             => RedirectToAction("Index")
            };
        }

        // ── CREATE POST ───────────────────────────────────────────────────

        [HttpPost] [ValidateAntiForgeryToken]
        public IActionResult CreateHourly(HourlyEmployeeViewModel vm)
        {
            if (!ModelState.IsValid)
            { ViewBag.EmployeeType = "Hourly"; return View(vm); }

            var emp = _employeeService.CreateHourlyEmployee(
                vm.FirstName, vm.LastName, vm.HoursWorked, vm.HourlyRate);
            _employeeService.Add(emp);
            return RedirectToAction("Index", new { type = "Hourly" });
        }

        [HttpPost] [ValidateAntiForgeryToken]
        public IActionResult CreatePieceWorker(PieceWorkerEmployeeViewModel vm)
        {
            if (!ModelState.IsValid)
            { ViewBag.EmployeeType = "PieceWorker"; return View(vm); }

            var emp = _employeeService.CreatePieceWorkerEmployee(
                vm.FirstName, vm.LastName, vm.PiecesMade, vm.PricePerPiece);
            _employeeService.Add(emp);
            return RedirectToAction("Index", new { type = "PieceWorker" });
        }

        [HttpPost] [ValidateAntiForgeryToken]
        public IActionResult CreateCommission(CommissionEmployeeViewModel vm)
        {
            if (!ModelState.IsValid)
            { ViewBag.EmployeeType = "Commission"; return View(vm); }

            var emp = _employeeService.CreateCommissionEmployee(
                vm.FirstName, vm.LastName, vm.SalesAmount, vm.CommissionPercentage);
            _employeeService.Add(emp);
            return RedirectToAction("Index", new { type = "Commission" });
        }

        [HttpPost] [ValidateAntiForgeryToken]
        public IActionResult CreateSalaried(SalariedEmployeeViewModel vm)
        {
            if (!ModelState.IsValid)
            { ViewBag.EmployeeType = "Salaried"; return View(vm); }

            var emp = _employeeService.CreateSalariedEmployee(
                vm.FirstName, vm.LastName, vm.Salary);
            _employeeService.Add(emp);
            return RedirectToAction("Index", new { type = "Salaried" });
        }

        // ── EDIT GET ──────────────────────────────────────────────────────
        // GET /Employees/Edit/5
        public IActionResult Edit(int id)
        {
            var emp = _employeeService.GetAllEmployees()
                          .FirstOrDefault(e => e.Id == id);
            if (emp == null) return NotFound();

            ViewBag.EmployeeId = id;

            return emp switch
            {
                HourlyEmployee h => View("EditHourly", new HourlyEmployeeViewModel
                {
                    FirstName   = h.FirstName, LastName = h.LastName,
                    HoursWorked = h.HoursWorked, HourlyRate = h.HourlyRate
                }),
                PieceWorkerEmployee p => View("EditPieceWorker", new PieceWorkerEmployeeViewModel
                {
                    FirstName     = p.FirstName, LastName = p.LastName,
                    PiecesMade    = p.PiecesMade, PricePerPiece = p.PricePerPiece
                }),
                CommissionEmployee c => View("EditCommission", new CommissionEmployeeViewModel
                {
                    FirstName            = c.FirstName, LastName = c.LastName,
                    SalesAmount          = c.SalesAmount,
                    CommissionPercentage = c.CommissionPercentage
                }),
                SalariedEmployee s => View("EditSalaried", new SalariedEmployeeViewModel
                {
                    FirstName = s.FirstName, LastName = s.LastName,
                    Salary    = s.Salary
                }),
                _ => NotFound()
            };
        }

        // ── EDIT POST ─────────────────────────────────────────────────────

        [HttpPost] [ValidateAntiForgeryToken]
        public IActionResult EditHourly(int id, HourlyEmployeeViewModel vm)
        {
            if (!ModelState.IsValid) { ViewBag.EmployeeId = id; return View(vm); }

            var emp = _employeeService.GetAllEmployees()
                          .OfType<HourlyEmployee>()
                          .FirstOrDefault(e => e.Id == id);
            if (emp == null) return NotFound();

            emp.FirstName = vm.FirstName; emp.LastName = vm.LastName;
            emp.HoursWorked = vm.HoursWorked; emp.HourlyRate = vm.HourlyRate;
            _employeeService.Update(emp);
            return RedirectToAction("Index", new { type = "Hourly" });
        }

        [HttpPost] [ValidateAntiForgeryToken]
        public IActionResult EditPieceWorker(int id, PieceWorkerEmployeeViewModel vm)
        {
            if (!ModelState.IsValid) { ViewBag.EmployeeId = id; return View(vm); }

            var emp = _employeeService.GetAllEmployees()
                          .OfType<PieceWorkerEmployee>()
                          .FirstOrDefault(e => e.Id == id);
            if (emp == null) return NotFound();

            emp.FirstName = vm.FirstName; emp.LastName = vm.LastName;
            emp.PiecesMade = vm.PiecesMade; emp.PricePerPiece = vm.PricePerPiece;
            _employeeService.Update(emp);
            return RedirectToAction("Index", new { type = "PieceWorker" });
        }

        [HttpPost] [ValidateAntiForgeryToken]
        public IActionResult EditCommission(int id, CommissionEmployeeViewModel vm)
        {
            if (!ModelState.IsValid) { ViewBag.EmployeeId = id; return View(vm); }

            var emp = _employeeService.GetAllEmployees()
                          .OfType<CommissionEmployee>()
                          .FirstOrDefault(e => e.Id == id);
            if (emp == null) return NotFound();

            emp.FirstName = vm.FirstName; emp.LastName = vm.LastName;
            emp.SalesAmount = vm.SalesAmount;
            emp.CommissionPercentage = vm.CommissionPercentage;
            _employeeService.Update(emp);
            return RedirectToAction("Index", new { type = "Commission" });
        }

        [HttpPost] [ValidateAntiForgeryToken]
        public IActionResult EditSalaried(int id, SalariedEmployeeViewModel vm)
        {
            if (!ModelState.IsValid) { ViewBag.EmployeeId = id; return View(vm); }

            var emp = _employeeService.GetAllEmployees()
                          .OfType<SalariedEmployee>()
                          .FirstOrDefault(e => e.Id == id);
            if (emp == null) return NotFound();

            emp.FirstName = vm.FirstName; emp.LastName = vm.LastName;
            emp.Salary = vm.Salary;
            _employeeService.Update(emp);
            return RedirectToAction("Index", new { type = "Salaried" });
        }

        // ── DELETE POST ───────────────────────────────────────────────────
        // POST /Employees/Delete
        [HttpPost] [ValidateAntiForgeryToken]
        public IActionResult Delete(int id, string type)
        {
            _employeeService.Delete(id);
            return RedirectToAction("Index", new { type });
        }

        // ── Private helper ────────────────────────────────────────────────
        private static string BuildDetails(Employee e) => e switch
        {
            HourlyEmployee h      => $"{h.HoursWorked}h @ ${h.HourlyRate}/h",
            PieceWorkerEmployee p => $"{p.PiecesMade} pcs @ ${p.PricePerPiece}/pc",
            CommissionEmployee c  => $"${c.SalesAmount} sales @ {c.CommissionPercentage:P0}",
            SalariedEmployee s    => $"${s.Salary}/wk",
            _                    => ""
        };
    }
}

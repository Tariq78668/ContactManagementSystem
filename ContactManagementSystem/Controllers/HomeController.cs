using System.Linq;
using System.Net;
using System.Web.Mvc;
using ContactManagementSystem.Models;

namespace ContactManagementSystem.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly CMSEntities _db = new CMSEntities();

        [HttpGet]
        public ActionResult Index()
        {
            var departments = _db.tblDepartments.OrderBy(d => d.DepartmentName).ToList();
            ViewBag.ListOfDepartment = new SelectList(departments, "DepartmentID", "DepartmentName");
            return View();
        }

        [HttpGet]
        public JsonResult GetEmployeeList()
        {
            var result = Json(ActiveEmployees().OrderBy(e => e.EmpID).ToList(), JsonRequestBehavior.AllowGet);
            result.MaxJsonLength = int.MaxValue; // the pictures quickly pass the default of 4 MB
            return result;
        }

        [HttpGet]
        public ActionResult GetEmployeeById(int employeeId)
        {
            var employee = ActiveEmployees().SingleOrDefault(e => e.EmpID == employeeId);
            if (employee == null)
            {
                return Error(HttpStatusCode.NotFound, "This employee no longer exists.");
            }

            var result = Json(employee, JsonRequestBehavior.AllowGet);
            result.MaxJsonLength = int.MaxValue;
            return result;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SaveDataInDatabase(EmployeeViewModel model)
        {
            if (!ModelState.IsValid)
            {
                var messages = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                return Error(HttpStatusCode.BadRequest, string.Join(" ", messages));
            }

            if (!_db.tblDepartments.Any(d => d.DepartmentID == model.DepartmentID))
            {
                return Error(HttpStatusCode.BadRequest, "This department no longer exists.");
            }

            tblEmployee employee;
            if (model.EmpID > 0)
            {
                employee = FindActive(model.EmpID);
                if (employee == null)
                {
                    return Error(HttpStatusCode.NotFound, "This employee no longer exists.");
                }
            }
            else
            {
                employee = new tblEmployee { IsDeleted = false };
                _db.tblEmployees.Add(employee);
            }

            employee.EmpName = model.EmpName;
            employee.EmpAddress = model.EmpAddress;
            employee.EmpContact = model.EmpContact;
            employee.DepartmentID = model.DepartmentID.Value;

            // No new picture means the current one stays.
            if (!string.IsNullOrEmpty(model.EmpImage))
            {
                employee.EmpImage = model.EmpImage;
            }

            _db.SaveChanges();

            return Json(true);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteEmployeeRecord(int employeeId)
        {
            var employee = FindActive(employeeId);
            if (employee == null)
            {
                return Error(HttpStatusCode.NotFound, "This employee no longer exists.");
            }

            // Employees are only marked as deleted, so the record can be brought back.
            employee.IsDeleted = true;
            _db.SaveChanges();

            return Json(true);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _db.Dispose();
            }

            base.Dispose(disposing);
        }

        private tblEmployee FindActive(int employeeId)
        {
            return _db.tblEmployees.SingleOrDefault(e => e.IsDeleted == false && e.EmpID == employeeId);
        }

        private IQueryable<EmployeeViewModel> ActiveEmployees()
        {
            return _db.tblEmployees
                .Where(e => e.IsDeleted == false)
                .Select(e => new EmployeeViewModel
                {
                    EmpID = e.EmpID,
                    EmpName = e.EmpName,
                    EmpAddress = e.EmpAddress,
                    EmpContact = e.EmpContact,
                    EmpImage = e.EmpImage,
                    DepartmentID = e.DepartmentID,
                    DepartmentName = e.tblDepartment.DepartmentName
                });
        }

        private JsonResult Error(HttpStatusCode status, string message)
        {
            Response.StatusCode = (int)status;
            Response.TrySkipIisCustomErrors = true;
            return Json(new { message }, JsonRequestBehavior.AllowGet);
        }
    }
}

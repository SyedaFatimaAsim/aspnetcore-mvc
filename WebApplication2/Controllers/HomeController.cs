
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using WebApplication2.Models;
using WebApplication2.Models.ViewModel;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using IHostingEnvironment = Microsoft.AspNetCore.Hosting.IHostingEnvironment;

namespace WebApplication2.Controllers
{
    //[Route("[controller]/[action

    [Authorize]
    public class HomeController : Controller
    {
        // private readonly ILogger<HomeController> _logger;
        private readonly IEmployeeRepository _employeeRepository;
        private readonly IHostingEnvironment hostingEnvironment;


        public HomeController(IEmployeeRepository employeeRepository, IHostingEnvironment hostingEnvironment)
        {
            //_logger = logger;
            _employeeRepository = employeeRepository;
            this.hostingEnvironment = hostingEnvironment;
        }
        //[Route("")]
        //[Route("Home")]
        //[Route("Home/Index")]
        //public IActionResult List()
        //{
        //    List<Employee> emp = _employeeRepository.GetAllEmployee();
        //    return View("~/Views/Home/Index.cshtml",emp);
        //}

        // [Route("")]
        /// <summary>
        /// /[Route("~/Home")]
        /// </summary>
        /// <returns></returns>
        //[Route("[action]")]
        //[Route("~/")]

        [AllowAnonymous]
        public IActionResult Index()
        {
            List<Employee> emp = _employeeRepository.GetAllEmployee();
            return View(emp);
        }

        // [Route("[action]/{id}")]
        // [Route("{id}")]

        [AllowAnonymous]
        public IActionResult Details(int id)
        {
            //throw new Exception("Error in Details View");
            Employee emp = _employeeRepository.GetEmployeeById(id);

            if(emp == null)
            {
                Response.StatusCode = 404;
                return View("EmployeeNotFound", id);
            }
            //ViewData["Employee"] = emp;
            //ViewData["Title"] = "Details";
            ViewBag.Model = emp;
            ViewBag.Title = "Details";
            //return View();
            return View(emp);
            // return View("Test"); Rhis returns teh tets.cs html as view
            //return View("../NewFolder/Test"); relative path kay sath we don't use file extension
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(EmployeeCreateViewModel newEmployeeVM)
        {
            if (ModelState.IsValid)
            {
                string uniqueFileName = null;
                if (newEmployeeVM.Photo != null)
                {
                    // The image must be uploaded to the images folder in wwwroot
                    // To get the path of the wwwroot folder we are using the inject
                    // HostingEnvironment service provided by ASP.NET Core
                    string uploadsFolder = Path.Combine(hostingEnvironment.WebRootPath, "Images");
                    // To make sure the file name is unique we are appending a new
                    // GUID value and and an underscore to the file name
                    uniqueFileName = Guid.NewGuid().ToString() + "_" + newEmployeeVM.Photo.FileName;
                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);
                    // Use CopyTo() method provided by IFormFile interface to
                    // copy the file to wwwroot/images folder
                    newEmployeeVM.Photo.CopyTo(new FileStream(filePath, FileMode.Create));
                }

                Employee employee = new Employee();
                employee = newEmployeeVM.Employee;
                employee.PhotoPath = uniqueFileName;
                ;

                _employeeRepository.Add(employee);
                return RedirectToAction("details", new { employee.Id });
            }

            return View();
        }

        public IActionResult Edit(int id)
        {
            Employee emp = _employeeRepository.GetEmployeeById(id);
            EmployeeEditViewModel employeeEditViewModel = new EmployeeEditViewModel();

            if (emp != null)
            {
                employeeEditViewModel.Id = emp.Id;
                employeeEditViewModel.Employee= emp;
                employeeEditViewModel.ExistingPhotoPath = emp.PhotoPath;
            }

            return View(employeeEditViewModel);
        }

        [HttpPost]
        public IActionResult Edit(EmployeeEditViewModel model)
        {
            // Check if the provided data is valid, if not rerender the edit view
            // so the user can correct and resubmit the edit form
            if (ModelState.IsValid)
            {
                // Retrieve the employee being edited from the database
                Employee employee = _employeeRepository.GetEmployeeById(model.Id);
                // Update the employee object with the data in the model object
                employee.Name = model.Employee.Name;
                employee.Email = model.Employee.Email;
                employee.Department = model.Employee.Department;

                // If the user wants to change the photo, a new photo will be
                // uploaded and the Photo property on the model object receives
                // the uploaded photo. If the Photo property is null, user did
                // not upload a new photo and keeps his existing photo
                if (model.Photo != null)
                {
                    // If a new photo is uploaded, the existing photo must be
                    // deleted. So check if there is an existing photo and delete
                    if (model.ExistingPhotoPath != null)
                    {
                        string filePath = Path.Combine(hostingEnvironment.WebRootPath,
                            "images", model.ExistingPhotoPath);
                        System.IO.File.Delete(filePath);
                    }
                    // Save the new photo in wwwroot/images folder and update
                    // PhotoPath property of the employee object which will be
                    // eventually saved in the database
                    employee.PhotoPath = ProcessUploadedFile(model);
                }

                // Call update method on the repository service passing it the
                // employee object to update the data in the database table
                Employee updatedEmployee = _employeeRepository.Update(employee);

                return RedirectToAction("index");
            }

            return View(model);
        }


        private string ProcessUploadedFile(EmployeeCreateViewModel model)
        {
            string uniqueFileName = null;

            if (model.Photo != null)
            {
                string uploadsFolder = Path.Combine(hostingEnvironment.WebRootPath, "Images");
                uniqueFileName = Guid.NewGuid().ToString() + "_" + model.Photo.FileName;
                string filePath = Path.Combine(uploadsFolder, uniqueFileName);
                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    model.Photo.CopyTo(fileStream);
                }
            }

            return uniqueFileName;
        }


        public IActionResult Delete(int id)
        {

            _employeeRepository.Delete(id);
            return RedirectToAction("index");
        }

        //public IActionResult Privacy()
        //{
        //    return View();
        //}

        //[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        //public IActionResult Error()
        //{
        //    return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        //}
    }
}
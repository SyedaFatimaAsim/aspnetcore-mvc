using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace WebApplication2.Controllers
{
    public class ErrorController : Controller
    {
        private readonly ILogger<ErrorController> _errorController;
        public ErrorController(ILogger<ErrorController>errorController)
        {
            _errorController = errorController;
        }

        [Route("Error/{statusCode}")]
        public IActionResult HttpStatusCodeHandler(int statusCode)
        {
            switch (statusCode)
            {
                case 404:
                    ViewBag.ErrorMessage = "Sorry, the resource you requested could not be found";
                    break;
            }

            return View("NotFound");

        }

        [Route("/Error")]
        [AllowAnonymous]
        public IActionResult Error() 
        {
            var exceptionDetails = HttpContext.Features.Get<IExceptionHandlerPathFeature>();
            _errorController.LogError($"The path {exceptionDetails.Path} " +
         $"threw an exception {exceptionDetails.Error}");
            /*
            ViewBag.ExceptionPath = exceptionDetails.Path;
            ViewBag.ExceptionMessage = exceptionDetails.Error.Message;
            ViewBag.Stacktrace = exceptionDetails.Error.StackTrace;
            */
            return View("Error");
        }
    }
}

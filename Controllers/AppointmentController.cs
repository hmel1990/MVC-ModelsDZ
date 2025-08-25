using Microsoft.AspNetCore.Mvc;
using MVC_ModelsDZ.Models;

namespace MVC_ModelsDZ.Controllers
{
    public class AppointmentController : Controller
    {

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Appointment model)
        {
            var modelView = new ViewModels.AppointmentViewModel
            {
                Reason = model.Reason,
                AppointmentDate = model.AppointmentDate
            };

            if (ModelState.IsValid)
            {
                
                return View("Confirm", modelView);
            }

            // Если ошибки — снова форма
            return View("Create", model);
        }
    }
}

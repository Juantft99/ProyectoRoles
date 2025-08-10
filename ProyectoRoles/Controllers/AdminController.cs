using Microsoft.AspNetCore.Mvc;

namespace ProyectoRoles.Controllers
{
    public class AdminController : Controller
    {
        public IActionResult Index()
        {
            return Redirect("/Identity/Account/Login");
        }
    }
}

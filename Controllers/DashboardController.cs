using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using MOM_1.Models;
using System.Data;
using System.Reflection;

namespace MOM_1.Controllers
{
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}

using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using MOM_1.Models;
using System.Data;

namespace MOM_1.Controllers
{
    public class AuthController : Controller
    {
        private readonly IConfiguration _configuration;

        public AuthController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // ================= LOGIN =================
        [HttpGet]
        public IActionResult Login()
        {
            return View(new MOM_Auth());
        }

        [HttpPost]
        public IActionResult Login(MOM_Auth model)
        {
            ModelState.Remove("ConfirmPassword");
            ModelState.Remove("Email");

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            string connStr = _configuration.GetConnectionString("DefaultConnection");

            using (SqlConnection con = new SqlConnection(connStr))
            {
                using (SqlCommand cmd = new SqlCommand("PR_MOM_User_Login", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@UserName", model.UserName.Trim());
                    cmd.Parameters.AddWithValue("@Password", model.Password.Trim());

                    con.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            HttpContext.Session.SetInt32("UserID", Convert.ToInt32(dr["UserID"]));
                            HttpContext.Session.SetString("UserName", dr["UserName"].ToString());

                            return RedirectToAction("Index", "Dashboard");
                        }
                    }
                }
            }

            ModelState.AddModelError("", "Invalid Username or Password");
            return View(model);
        }

        // ================= SIGNUP =================
        [HttpGet]
        public IActionResult SignUp()
        {
            return View(new MOM_Auth());
        }

        [HttpPost]
        public IActionResult SignUp(MOM_Auth model)
        {
            if (model.Password != model.ConfirmPassword)
            {
                ModelState.AddModelError("ConfirmPassword", "Passwords do not match");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            string connStr = _configuration.GetConnectionString("DefaultConnection");

            using (SqlConnection con = new SqlConnection(connStr))
            {
                using (SqlCommand cmd = new SqlCommand("PR_MOM_User_Insert", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@UserName", model.UserName.Trim());
                    cmd.Parameters.AddWithValue("@Email", model.Email.Trim());
                    cmd.Parameters.AddWithValue("@Password", model.Password.Trim());

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            return RedirectToAction("Login");
        }
    }
}
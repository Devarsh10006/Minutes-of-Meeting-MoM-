using Microsoft.AspNetCore.Mvc;
using MOM_1.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace MOM_1.Controllers
{
    public class DepartmentController : Controller
    {
        private readonly IConfiguration _configuration;

        public DepartmentController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // ================= LIST =================
        public IActionResult List()
        {
            List<MOM_Department> list = new List<MOM_Department>();

            int? userID = HttpContext.Session.GetInt32("UserID");
            if (userID == null)
                return RedirectToAction("Login", "Auth");

            SqlConnection con = new SqlConnection(
                _configuration.GetConnectionString("DefaultConnection"));

            SqlCommand cmd = new SqlCommand("PR_MOM_Department_SelectAll", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@UserID", userID);

            con.Open();
            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                MOM_Department d = new MOM_Department();
                d.DepartmentID = Convert.ToInt32(dr["DepartmentID"]);
                d.DepartmentName = dr["DepartmentName"].ToString();

                list.Add(d);
            }

            dr.Close();
            con.Close();

            return View("DepartmentList", list);
        }

        // ================= ADD / EDIT =================
        public IActionResult Index(int? id)
        {
            int? userID = HttpContext.Session.GetInt32("UserID");
            if (userID == null)
                return RedirectToAction("Login", "Auth");

            if (id == null)
                return View("DepartmentCUD", new MOM_Department());

            MOM_Department model = new MOM_Department();

            SqlConnection con = new SqlConnection(
                _configuration.GetConnectionString("DefaultConnection"));

            SqlCommand cmd = new SqlCommand("PR_MOM_Department_SelectByPK", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@DepartmentID", id);
            cmd.Parameters.AddWithValue("@UserID", userID);

            con.Open();
            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                model.DepartmentID = Convert.ToInt32(dr["DepartmentID"]);
                model.DepartmentName = dr["DepartmentName"].ToString();
            }

            dr.Close();
            con.Close();

            return View("DepartmentCUD", model);
        }

        // ================= SAVE =================
        [HttpPost]
        public IActionResult Save(MOM_Department model)
        {
            int? userID = HttpContext.Session.GetInt32("UserID");
            if (userID == null)
                return RedirectToAction("Login", "Auth");

            if (!ModelState.IsValid)
                return View("DepartmentCUD", model);

            SqlConnection con = new SqlConnection(
                _configuration.GetConnectionString("DefaultConnection"));

            SqlCommand cmd;

            if (model.DepartmentID == 0)
            {
                cmd = new SqlCommand("PR_MOM_Department_Insert", con);

                cmd.Parameters.AddWithValue("@DepartmentName", model.DepartmentName);
                cmd.Parameters.AddWithValue("@UserID", userID);
            }
            else
            {
                cmd = new SqlCommand("PR_MOM_Department_UpdateByPK", con);

                cmd.Parameters.AddWithValue("@DepartmentID", model.DepartmentID);
                cmd.Parameters.AddWithValue("@DepartmentName", model.DepartmentName);
                cmd.Parameters.AddWithValue("@UserID", userID);
            }

            cmd.CommandType = CommandType.StoredProcedure;

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            if (model.DepartmentID == 0)
                TempData["Success"] = "Department added successfully!";
            else
                TempData["Warning"] = "Department updated successfully!";


            return RedirectToAction("List");
        }

        // ================= DELETE =================
        public IActionResult Delete(int id)
        {
            int? userID = HttpContext.Session.GetInt32("UserID");
            if (userID == null)
                return RedirectToAction("Login", "Auth");

            SqlConnection con = new SqlConnection(
                _configuration.GetConnectionString("DefaultConnection"));

            SqlCommand cmd = new SqlCommand("PR_MOM_Department_DeleteByPK", con);

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@DepartmentID", id);
            cmd.Parameters.AddWithValue("@UserID", userID);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            TempData["Danger"] = "Department deleted successfully!";

            return RedirectToAction("List");
        }
    }
}
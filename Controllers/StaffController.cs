using ClosedXML.Excel;
using DocumentFormat.OpenXml.EMMA;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using MOM_1.Models;
using System.Data;
using System.Data;
using System.IO;


namespace MOM_1.Controllers
{
    public class StaffController : Controller
    {
        private readonly IConfiguration _configuration;

        public StaffController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        private int GetUserID()
        {
            return HttpContext.Session.GetInt32("UserID") ?? 0;
        }

        public IActionResult Index()
        {
            int userID = GetUserID();

            if (userID == 0)
                return RedirectToAction("Login", "Auth");

            ViewBag.DepartmentList = LoadDropdowns();
            return View("StaffCUD", new MOM_Staff());
        }

        // ================= SAVE =================
        [HttpPost]
        public IActionResult Save(MOM_Staff model)
        {
            int userID = GetUserID();

            if (userID == 0)
                return RedirectToAction("Login", "Auth");

            if (model.DepartmentID <= 0)
                ModelState.AddModelError("DepartmentID", "Select department");

            if (string.IsNullOrWhiteSpace(model.StaffName))
                ModelState.AddModelError("StaffName", "Staff Name required");

            if (string.IsNullOrWhiteSpace(model.MobileNo))
                ModelState.AddModelError("MobileNo", "Mobile required");

            if (string.IsNullOrWhiteSpace(model.EmailAddress))
                ModelState.AddModelError("EmailAddress", "Email required");

            if (!ModelState.IsValid)
            {
                ViewBag.DepartmentList = LoadDropdowns();
                return View("StaffCUD", model);
            }

            using (SqlConnection con = new SqlConnection(
                _configuration.GetConnectionString("DefaultConnection")))
            {
                SqlCommand cmd;

                if (model.StaffID == 0)
                {
                    cmd = new SqlCommand("PR_MOM_Staff_Insert", con);
                }
                else
                {
                    cmd = new SqlCommand("PR_MOM_Staff_UpdateByPK", con);
                    cmd.Parameters.AddWithValue("@StaffID", model.StaffID);
                }

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@DepartmentID", model.DepartmentID);
                cmd.Parameters.AddWithValue("@StaffName", model.StaffName);
                cmd.Parameters.AddWithValue("@MobileNo", model.MobileNo);
                cmd.Parameters.AddWithValue("@EmailAddress", model.EmailAddress);

                cmd.Parameters.AddWithValue("@Remarks",
                    string.IsNullOrWhiteSpace(model.Remarks) ? (object)DBNull.Value : model.Remarks);

                cmd.Parameters.AddWithValue("@UserID", userID);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            return RedirectToAction("List");
        }


        [HttpGet]
        public IActionResult List()
        {
            int userID = GetUserID();
            if (userID == 0)
                return RedirectToAction("Login", "Auth");

            List<MOM_Staff> staffList = GetStaffList(userID);
            return View("StaffList", staffList);
        }

        [HttpPost]
        public IActionResult List(IFormCollection formData)
        {
            int userID = GetUserID();
            if (userID == 0)
                return RedirectToAction("Login", "Auth");

            string searchText = formData["SearchText"].ToString().Trim();

            List<MOM_Staff> staffList = GetStaffList(userID);

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                string lower = searchText.ToLower();

                staffList = staffList.Where(s =>
                    s.StaffName.ToLower().Contains(lower) ||
                    s.MobileNo.ToLower().Contains(lower) ||
                    s.EmailAddress.ToLower().Contains(lower)
                ).ToList();
            }

            ViewBag.SearchText = searchText;

            return View("StaffList", staffList);
        }

        // ================= SHARED HELPER =================
        private List<MOM_Staff> GetStaffList(int userID)
        {
            List<MOM_Staff> staffList = new List<MOM_Staff>();

            using (SqlConnection con = new SqlConnection(
                _configuration.GetConnectionString("DefaultConnection")))
            {
                SqlCommand cmd = new SqlCommand("PR_MOM_Staff_SelectAll", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UserID", userID);

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    MOM_Staff staff = new MOM_Staff();
                    staff.StaffID = Convert.ToInt32(reader["StaffID"]);
                    staff.DepartmentID = Convert.ToInt32(reader["DepartmentID"]);
                    staff.StaffName = reader["StaffName"].ToString();
                    staff.MobileNo = reader["MobileNo"].ToString();
                    staff.EmailAddress = reader["EmailAddress"].ToString();
                    staff.Remarks = reader["Remarks"]?.ToString();
                    staffList.Add(staff);
                }

                reader.Close();
            }

            TempData["Success"] = "Staff deleted successfully!";

            return staffList;
        }

        // ================= EDIT =================
        public IActionResult Edit(int id)
        {
            int userID = GetUserID();

            if (userID == 0)
                return RedirectToAction("Login", "Auth");

            MOM_Staff staff = new MOM_Staff();

            using (SqlConnection con = new SqlConnection(
                _configuration.GetConnectionString("DefaultConnection")))
            {
                SqlCommand cmd = new SqlCommand("PR_MOM_Staff_SelectByPK", con);

                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@StaffID", id);
                cmd.Parameters.AddWithValue("@UserID", userID);

                con.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    staff.StaffID = Convert.ToInt32(reader["StaffID"]);
                    staff.DepartmentID = Convert.ToInt32(reader["DepartmentID"]);
                    staff.StaffName = reader["StaffName"].ToString();
                    staff.MobileNo = reader["MobileNo"].ToString();
                    staff.EmailAddress = reader["EmailAddress"].ToString();
                    staff.Remarks = reader["Remarks"]?.ToString();
                }

                reader.Close();
            }

            ViewBag.DepartmentList = LoadDropdowns();

            TempData["Warning"] = "Staff deleted successfully!";

            return View("StaffCUD", staff);
        }

        // ================= DELETE =================
        public IActionResult Delete(int id)
        {
            int userID = GetUserID();

            if (userID == 0)
                return RedirectToAction("Login", "Auth");

            using (SqlConnection con = new SqlConnection(
                _configuration.GetConnectionString("DefaultConnection")))
            {
                SqlCommand cmd = new SqlCommand(
                    "PR_MOM_Staff_DeleteByPK", con);

                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@StaffID", id);
                cmd.Parameters.AddWithValue("@UserID", userID);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            TempData["Danger"] = "Staff deleted successfully!";

            return RedirectToAction("List");
        }

        // ================= DROPDOWN =================
        private List<SelectListItem> LoadDropdowns()
        {
            int userID = GetUserID();

            List<SelectListItem> deptList = new List<SelectListItem>();

            using (SqlConnection con = new SqlConnection(
                _configuration.GetConnectionString("DefaultConnection")))
            {
                SqlCommand cmd = new SqlCommand("PR_MOM_Department_SelectAll", con);

                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UserID", userID);

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    deptList.Add(new SelectListItem
                    {
                        Value = reader["DepartmentID"].ToString(),
                        Text = reader["DepartmentName"].ToString()
                    });
                }

                reader.Close();
            }

            return deptList;
        }

        public IActionResult ExportStaffToExcel(string searchText)
        {
            int userID = GetUserID();
            if (userID == 0)
                return RedirectToAction("Login", "Auth");

            List<MOM_Staff> staffList = GetStaffList(userID);

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                string lower = searchText.ToLower().Trim();

                staffList = staffList.Where(s =>
                    s.StaffName.ToLower().Contains(lower) ||
                    s.MobileNo.ToLower().Contains(lower) ||
                    s.EmailAddress.ToLower().Contains(lower)
                ).ToList();
            }

            using (var workbook = new XLWorkbook())
            {
                var ws = workbook.Worksheets.Add("Staff List");

                ws.Cell(1, 1).Value = "#";
                ws.Cell(1, 2).Value = "Staff Name";
                ws.Cell(1, 3).Value = "Department";
                ws.Cell(1, 4).Value = "Mobile";
                ws.Cell(1, 5).Value = "Email";
                ws.Cell(1, 6).Value = "Remarks";

                var headerRow = ws.Range("A1:F1");
                headerRow.Style.Font.Bold = true;
                headerRow.Style.Fill.BackgroundColor = XLColor.DarkBlue;
                headerRow.Style.Font.FontColor = XLColor.White;

                int row = 2;
                int sr = 1;
                foreach (var item in staffList)
                {
                    ws.Cell(row, 1).Value = sr++;
                    ws.Cell(row, 2).Value = item.StaffName;
                    ws.Cell(row, 3).Value = item.DepartmentID;
                    ws.Cell(row, 4).Value = item.MobileNo;
                    ws.Cell(row, 5).Value = item.EmailAddress;
                    ws.Cell(row, 6).Value = item.Remarks ?? "";
                    row++;
                }

                ws.Cell(row + 1, 1).Value = "Total Staff:";
                ws.Cell(row + 1, 2).Value = staffList.Count;
                ws.Cell(row + 1, 1).Style.Font.Bold = true;

                ws.Columns().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    var content = stream.ToArray();

                    return File(
                        content,
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        $"StaffList_{DateTime.Now:ddMMyyyy}.xlsx"
                    );
                }
            }
        }
    }
}
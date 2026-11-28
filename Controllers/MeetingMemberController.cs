using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using MOM_1.Models;
using System.Data;

namespace MOM_1.Controllers
{
    public class MeetingMemberController : Controller
    {
        private readonly IConfiguration _configuration;

        public MeetingMemberController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // ================= INDEX =================
        public IActionResult Index()
        {
            int? userID = HttpContext.Session.GetInt32("UserID");
            if (userID == null)
                return RedirectToAction("Login", "Auth");

            LoadDropdowns(userID.Value);
            return View("MeetingMemberCUD", new MOM_MeetingMember());
        }

        // ================= EDIT =================
        public IActionResult Edit(int id)
        {
            int? userID = HttpContext.Session.GetInt32("UserID");
            if (userID == null)
                return RedirectToAction("Login", "Auth");

            MOM_MeetingMember model = new MOM_MeetingMember();

            using (SqlConnection con = new SqlConnection(
                _configuration.GetConnectionString("DefaultConnection")))
            {
                SqlCommand cmd = new SqlCommand("PR_MOM_MeetingMember_SelectByPK", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@MeetingMemberID", id);
                cmd.Parameters.AddWithValue("@UserID", userID);

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    model.MeetingMemberID = Convert.ToInt32(reader["MeetingMemberID"]);
                    model.MeetingID = Convert.ToInt32(reader["MeetingID"]);
                    model.StaffID = Convert.ToInt32(reader["StaffID"]);
                    model.IsPresent = Convert.ToBoolean(reader["IsPresent"]);
                    model.Remarks = reader["Remarks"]?.ToString();
                    model.Created = Convert.ToDateTime(reader["Created"]);
                    model.Modified = Convert.ToDateTime(reader["Modified"]);
                }
                else
                {
                    TempData["Danger"] = "Record not found.";
                    return RedirectToAction("List");
                }
            }

            LoadDropdowns(userID.Value);
            return View("MeetingMemberCUD", model);
        }

        // ================= LIST =================
        public IActionResult List()
        {
            int? userID = HttpContext.Session.GetInt32("UserID");
            if (userID == null)
                return RedirectToAction("Login", "Auth");

            List<MOM_MeetingMember> list = new List<MOM_MeetingMember>();

            using (SqlConnection con = new SqlConnection(
                _configuration.GetConnectionString("DefaultConnection")))
            {
                SqlCommand cmd = new SqlCommand("PR_MOM_MeetingMember_SelectAll", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UserID", userID);

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    MOM_MeetingMember m = new MOM_MeetingMember
                    {
                        MeetingMemberID = Convert.ToInt32(reader["MeetingMemberID"]),
                        MeetingID = Convert.ToInt32(reader["MeetingID"]),
                        StaffID = Convert.ToInt32(reader["StaffID"]),
                        IsPresent = Convert.ToBoolean(reader["IsPresent"]),
                        Remarks = reader["Remarks"]?.ToString(),
                        Created = Convert.ToDateTime(reader["Created"]),
                        Modified = Convert.ToDateTime(reader["Modified"]),
                        MeetingDate = Convert.ToDateTime(reader["MeetingDate"]),
                        StaffName = reader["StaffName"]?.ToString(),
                        DepartmentName = reader["DepartmentName"]?.ToString()
                    };
                    list.Add(m);
                }
            }

            return View("MeetingMemberList", list);
        }

        // ================= SAVE =================
        [HttpPost]
        public IActionResult Save(MOM_MeetingMember model)
        {
            int? userID = HttpContext.Session.GetInt32("UserID");
            if (userID == null)
                return RedirectToAction("Login", "Auth");

            if (model.MeetingID <= 0)
                ModelState.AddModelError("MeetingID", "Select meeting");

            if (model.StaffID <= 0)
                ModelState.AddModelError("StaffID", "Select staff");

            if (!model.IsPresent && string.IsNullOrWhiteSpace(model.Remarks))
                ModelState.AddModelError("Remarks", "Remarks required if absent");

            if (!ModelState.IsValid)
            {
                LoadDropdowns(userID.Value);
                return View("MeetingMemberCUD", model);
            }

            using (SqlConnection con = new SqlConnection(
                _configuration.GetConnectionString("DefaultConnection")))
            {
                SqlCommand cmd;

                if (model.MeetingMemberID == 0)
                {
                    cmd = new SqlCommand("PR_MOM_MeetingMember_Insert", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@MeetingID", model.MeetingID);
                    cmd.Parameters.AddWithValue("@StaffID", model.StaffID);
                    cmd.Parameters.AddWithValue("@IsPresent", model.IsPresent);
                    cmd.Parameters.AddWithValue("@Remarks",
                        string.IsNullOrEmpty(model.Remarks) ? (object)DBNull.Value : model.Remarks);
                    cmd.Parameters.AddWithValue("@UserID", userID);
                }
                else
                {
                    cmd = new SqlCommand("PR_MOM_MeetingMember_UpdateByPK", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@MeetingMemberID", model.MeetingMemberID);
                    cmd.Parameters.AddWithValue("@IsPresent", model.IsPresent);
                    cmd.Parameters.AddWithValue("@Remarks",
                        string.IsNullOrEmpty(model.Remarks) ? (object)DBNull.Value : model.Remarks);
                    cmd.Parameters.AddWithValue("@UserID", userID);
                }

                con.Open();
                cmd.ExecuteNonQuery();
            }

            TempData[model.MeetingMemberID == 0 ? "Success" : "Warning"] =
                model.MeetingMemberID == 0
                    ? "Meeting Member added successfully!"
                    : "Meeting Member updated successfully!";

            return RedirectToAction("List");
        }

        // ================= DELETE =================
        [HttpPost]
        public IActionResult Delete(int id)
        {
            int? userID = HttpContext.Session.GetInt32("UserID");
            if (userID == null)
                return RedirectToAction("Login", "Auth");

            using (SqlConnection con = new SqlConnection(
                _configuration.GetConnectionString("DefaultConnection")))
            {
                SqlCommand cmd = new SqlCommand("PR_MOM_MeetingMember_DeleteByPK", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MeetingMemberID", id);
                cmd.Parameters.AddWithValue("@UserID", userID);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            TempData["Danger"] = "Meeting Member deleted successfully!";
            return RedirectToAction("List");
        }

        // ================= DROPDOWNS =================
        private void LoadDropdowns(int userID)
        {
            // -------- Meeting Dropdown --------
            List<SelectListItem> meetingList = new List<SelectListItem>();

            using (SqlConnection con = new SqlConnection(
                _configuration.GetConnectionString("DefaultConnection")))
            {
                SqlCommand cmd = new SqlCommand("PR_MOM_Meetings_SelectAll", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UserID", userID);

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    string val = reader["MeetingID"].ToString()!;
                    if (!meetingList.Any(x => x.Value == val))
                    {
                        meetingList.Add(new SelectListItem
                        {
                            Value = val,
                            Text = Convert.ToDateTime(reader["MeetingDate"]).ToString("dd-MM-yyyy")
                        });
                    }
                }
            }
            ViewBag.MeetingList = meetingList;

            // -------- Staff Dropdown --------
            List<SelectListItem> staffList = new List<SelectListItem>();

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
                    staffList.Add(new SelectListItem
                    {
                        Value = reader["StaffID"].ToString(),
                        Text = reader["StaffName"].ToString()
                    });
                }
            }
            ViewBag.StaffList = staffList;
        }
    }
}
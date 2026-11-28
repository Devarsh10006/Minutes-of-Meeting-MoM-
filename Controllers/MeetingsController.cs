using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using MOM_1.Models;
using System.Data;

namespace MOM_1.Controllers
{
    public class MeetingsController : Controller
    {
        private readonly IConfiguration _configuration;

        public MeetingsController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // ================= LIST =================
        public IActionResult List()
        {
            int? userID = HttpContext.Session.GetInt32("UserID");
            if (userID == null)
                return RedirectToAction("Login", "Auth");

            List<MOM_Meetings> meetingsList = new List<MOM_Meetings>();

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
                    meetingsList.Add(new MOM_Meetings
                    {
                        MeetingID = Convert.ToInt32(reader["MeetingID"]),
                        MeetingDate = Convert.ToDateTime(reader["MeetingDate"]),
                        MeetingVenueName = reader["MeetingVenueName"]?.ToString(),
                        MeetingTypeName = reader["MeetingTypeName"]?.ToString(),
                        DepartmentName = reader["DepartmentName"]?.ToString(),
                        MeetingDescription = reader["MeetingDescription"]?.ToString(),
                        DocumentPath = reader["DocumentPath"]?.ToString(),
                        Created = Convert.ToDateTime(reader["Created"]),
                        Modified = Convert.ToDateTime(reader["Modified"]),
                        IsCancelled = reader["IsCancelled"] != DBNull.Value
                                                ? Convert.ToBoolean(reader["IsCancelled"])
                                                : false,
                        CancellationReason = reader["CancellationReason"]?.ToString()
                    });
                }
            }

            return View("MeetingsList", meetingsList);
        }

        // ================= ADD / EDIT =================
        public IActionResult Index(int? id)
        {
            int? userID = HttpContext.Session.GetInt32("UserID");
            if (userID == null)
                return RedirectToAction("Login", "Auth");

            LoadDropdowns(userID.Value);

            if (id == null)
                return View("MeetingsCUD", new MOM_Meetings());

            MOM_Meetings model = new MOM_Meetings();

            using (SqlConnection con = new SqlConnection(
                _configuration.GetConnectionString("DefaultConnection")))
            {
                SqlCommand cmd = new SqlCommand("PR_MOM_Meetings_SelectByPK", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MeetingID", id);
                cmd.Parameters.AddWithValue("@UserID", userID);

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    model.MeetingID = Convert.ToInt32(reader["MeetingID"]);
                    model.MeetingDate = Convert.ToDateTime(reader["MeetingDate"]);
                    model.MeetingVenueID = Convert.ToInt32(reader["MeetingVenueID"]);
                    model.MeetingTypeID = Convert.ToInt32(reader["MeetingTypeID"]);
                    model.DepartmentID = Convert.ToInt32(reader["DepartmentID"]);
                    model.MeetingDescription = reader["MeetingDescription"]?.ToString();
                    model.DocumentPath = reader["DocumentPath"]?.ToString();
                    model.IsCancelled = Convert.ToBoolean(reader["IsCancelled"]);
                    model.CancellationReason = reader["CancellationReason"]?.ToString();

                    if (reader["CancellationDateTime"] != DBNull.Value)
                        model.CancellationDateTime = Convert.ToDateTime(reader["CancellationDateTime"]);
                }
                else
                {
                    TempData["Danger"] = "Meeting not found.";
                    return RedirectToAction("List");
                }
            }

            return View("MeetingsCUD", model);
        }

        // ================= SAVE =================
        [HttpPost]
        public IActionResult Save(MOM_Meetings model, IFormFile? DocumentFile)
        {
            int? userID = HttpContext.Session.GetInt32("UserID");
            if (userID == null)
                return RedirectToAction("Login", "Auth");

            // Past date check only for NEW meetings, not edits
            if (model.MeetingID == 0 && model.MeetingDate < DateTime.Now)
            {
                ModelState.AddModelError("MeetingDate",
                    "Meeting date and time can't be in the past");
            }

            if (!ModelState.IsValid)
            {
                LoadDropdowns(userID.Value);
                return View("MeetingsCUD", model);
            }

            // ---- File Upload ----
            if (DocumentFile != null && DocumentFile.Length > 0)
            {
                string uploadsFolder = Path.Combine(
                    Directory.GetCurrentDirectory(), "wwwroot", "uploads");

                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);

                string uniqueFileName = Guid.NewGuid().ToString() + "_" + DocumentFile.FileName;
                string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                    DocumentFile.CopyTo(stream);

                model.DocumentPath = "/uploads/" + uniqueFileName;
            }

            using (SqlConnection con = new SqlConnection(
                _configuration.GetConnectionString("DefaultConnection")))
            {
                SqlCommand cmd;

                if (model.MeetingID == 0)
                {
                    // ---- INSERT ----
                    cmd = new SqlCommand("PR_MOM_Meetings_Insert", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@MeetingDate", model.MeetingDate);
                    cmd.Parameters.AddWithValue("@MeetingVenueID", model.MeetingVenueID);
                    cmd.Parameters.AddWithValue("@MeetingTypeID", model.MeetingTypeID);
                    cmd.Parameters.AddWithValue("@DepartmentID", model.DepartmentID);
                    cmd.Parameters.AddWithValue("@IsCancelled", model.IsCancelled ?? false);
                    cmd.Parameters.AddWithValue("@MeetingDescription",
                        string.IsNullOrEmpty(model.MeetingDescription)
                            ? (object)DBNull.Value : model.MeetingDescription);
                    cmd.Parameters.AddWithValue("@DocumentPath",
                        string.IsNullOrEmpty(model.DocumentPath)
                            ? (object)DBNull.Value : model.DocumentPath);
                    cmd.Parameters.AddWithValue("@UserID", userID);
                }
                else
                {
                    // ---- UPDATE ----
                    cmd = new SqlCommand("PR_MOM_Meetings_UpdateByPK", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@MeetingID", model.MeetingID);
                    cmd.Parameters.AddWithValue("@MeetingDate", model.MeetingDate);
                    cmd.Parameters.AddWithValue("@MeetingVenueID", model.MeetingVenueID);
                    cmd.Parameters.AddWithValue("@MeetingTypeID", model.MeetingTypeID);
                    cmd.Parameters.AddWithValue("@DepartmentID", model.DepartmentID);
                    cmd.Parameters.AddWithValue("@IsCancelled", model.IsCancelled ?? false);
                    cmd.Parameters.AddWithValue("@MeetingDescription",
                        string.IsNullOrEmpty(model.MeetingDescription)
                            ? (object)DBNull.Value : model.MeetingDescription);
                    cmd.Parameters.AddWithValue("@DocumentPath",
                        string.IsNullOrEmpty(model.DocumentPath)
                            ? (object)DBNull.Value : model.DocumentPath);
                    cmd.Parameters.AddWithValue("@CancellationReason",
                        string.IsNullOrEmpty(model.CancellationReason)
                            ? (object)DBNull.Value : model.CancellationReason);
                    cmd.Parameters.AddWithValue("@UserID", userID);
                }

                con.Open();
                cmd.ExecuteNonQuery();
            }

            TempData[model.MeetingID == 0 ? "Success" : "Warning"] =
                model.MeetingID == 0
                    ? "Meeting scheduled successfully!"
                    : "Meeting updated successfully!";

            return RedirectToAction("List");
        }

        // ================= DELETE =================
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            int? userID = HttpContext.Session.GetInt32("UserID");
            if (userID == null)
                return RedirectToAction("Login", "Auth");

            using (SqlConnection con = new SqlConnection(
                _configuration.GetConnectionString("DefaultConnection")))
            {
                SqlCommand cmd = new SqlCommand("PR_MOM_Meetings_DeleteByPK", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MeetingID", id);
                cmd.Parameters.AddWithValue("@UserID", userID);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            TempData["Danger"] = "Meeting deleted successfully!";
            return RedirectToAction("List");
        }

        // ================= DROPDOWNS =================
        private void LoadDropdowns(int userID)
        {
            string cs = _configuration.GetConnectionString("DefaultConnection")!;

            // Meeting Type
            List<SelectListItem> meetingTypes = new();
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand("PR_MOM_MeetingType_SelectAll", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UserID", userID);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                    meetingTypes.Add(new SelectListItem
                    {
                        Value = reader["MeetingTypeID"].ToString(),
                        Text = reader["MeetingTypeName"].ToString()
                    });
            }
            ViewBag.MeetingTypes = meetingTypes;

            // Department
            List<SelectListItem> departments = new();
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand("PR_MOM_Department_SelectAll", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UserID", userID);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                    departments.Add(new SelectListItem
                    {
                        Value = reader["DepartmentID"].ToString(),
                        Text = reader["DepartmentName"].ToString()
                    });
            }
            ViewBag.Departments = departments;

            // Venue
            List<SelectListItem> venues = new();
            using (SqlConnection con = new SqlConnection(cs))
            {
                SqlCommand cmd = new SqlCommand("PR_MOM_MeetingVenue_SelectAll", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UserID", userID);
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                    venues.Add(new SelectListItem
                    {
                        Value = reader["MeetingVenueID"].ToString(),
                        Text = reader["MeetingVenueName"].ToString()
                    });
            }
            ViewBag.Venues = venues;
        }
    }
}   
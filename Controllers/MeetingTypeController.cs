//using Microsoft.AspNetCore.Mvc;
//using Microsoft.Data.SqlClient;
//using MOM_1.Models;
//using System.Data;

//namespace MOM_1.Controllers
//{
//    public class MeetingTypeController : Controller
//    {
//        private readonly IConfiguration _configuration;

//        public MeetingTypeController(IConfiguration configuration)
//        {
//            _configuration = configuration;
//        }

//        private int GetUserID() =>
//            HttpContext.Session.GetInt32("UserID") ?? 0;

//        // ================= Add / Edit =================
//        public IActionResult Index(int? id)
//        {
//            int userID = GetUserID();
//            if (userID == 0)
//                return RedirectToAction("Login", "Auth");

//            if (id == null)
//                return View("MeetingTypeCUD", new MOM_MeetingType());

//            MOM_MeetingType meetingType = new MOM_MeetingType();

//            using (SqlConnection con = new SqlConnection(
//                _configuration.GetConnectionString("DefaultConnection")))
//            {
//                SqlCommand cmd = new SqlCommand("PR_MOM_MeetingType_SelectByPK", con);
//                cmd.CommandType = CommandType.StoredProcedure;
//                cmd.Parameters.AddWithValue("@MeetingTypeID", id);
//                cmd.Parameters.AddWithValue("@UserID", userID);

//                con.Open();
//                SqlDataReader reader = cmd.ExecuteReader();

//                if (reader.Read())
//                {
//                    meetingType.MeetingTypeID = Convert.ToInt32(reader["MeetingTypeID"]);
//                    meetingType.MeetingTypeName = reader["MeetingTypeName"]?.ToString();
//                    meetingType.Remarks = reader["Remarks"] == DBNull.Value ? null : reader["Remarks"].ToString();
//                }
//                else
//                {
//                    TempData["Danger"] = "Record not found.";
//                    return RedirectToAction("List");
//                }
//            }

//            return View("MeetingTypeCUD", meetingType);
//        }

//        // ================= SAVE =================
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public IActionResult Save(MOM_MeetingType model)
//        {
//            int userID = GetUserID();
//            if (userID == 0)
//                return RedirectToAction("Login", "Auth");

//            if (string.IsNullOrWhiteSpace(model.MeetingTypeName))
//                ModelState.AddModelError("MeetingTypeName", "Meeting Type Name cannot be empty");

//            if (!ModelState.IsValid)
//                return View("MeetingTypeCUD", model);

//            using (SqlConnection con = new SqlConnection(
//                _configuration.GetConnectionString("DefaultConnection")))
//            {
//                SqlCommand cmd;

//                if (model.MeetingTypeID == 0)
//                {
//                    cmd = new SqlCommand("PR_MOM_MeetingType_Insert", con);
//                }
//                else
//                {
//                    cmd = new SqlCommand("PR_MOM_MeetingType_UpdateByPK", con);
//                    cmd.Parameters.AddWithValue("@MeetingTypeID", model.MeetingTypeID);
//                }

//                cmd.CommandType = CommandType.StoredProcedure;
//                cmd.Parameters.AddWithValue("@MeetingTypeName", string.IsNullOrWhiteSpace(model.Remarks) ? (object)DBNull.Value : model.Remarks);
//                cmd.Parameters.AddWithValue("@UserID", userID);

//                con.Open();
//                cmd.ExecuteNonQuery();
//            }

//            TempData[model.MeetingTypeID == 0 ? "Success" : "Warning"] =
//                model.MeetingTypeID == 0 ? "Meeting Type added successfully!" : "Meeting Type updated successfully!";

//            return RedirectToAction("List");
//        }

//        // ================= LIST =================
//        public IActionResult List()
//        {
//            int userID = GetUserID();
//            if (userID == 0)
//                return RedirectToAction("Login", "Auth");

//            List<MOM_MeetingType> meetingTypeList = new List<MOM_MeetingType>();

//            using (SqlConnection con = new SqlConnection(
//                _configuration.GetConnectionString("DefaultConnection")))
//            {
//                SqlCommand cmd = new SqlCommand("PR_MOM_MeetingType_SelectAll", con);
//                cmd.CommandType = CommandType.StoredProcedure;
//                cmd.Parameters.AddWithValue("@UserID", userID);

//                con.Open();
//                SqlDataReader reader = cmd.ExecuteReader();

//                while (reader.Read())
//                {
//                    meetingTypeList.Add(new MOM_MeetingType
//                    {
//                        MeetingTypeID = Convert.ToInt32(reader["MeetingTypeID"]),
//                        MeetingTypeName = reader["MeetingTypeName"]?.ToString(),
//                        Remarks = reader["Remarks"] == DBNull.Value
//                                            ? null : reader["Remarks"].ToString(),
//                        Created = Convert.ToDateTime(reader["Created"]),
//                        Modified = Convert.ToDateTime(reader["Modified"])
//                    });
//                }
//            }

//            return View("MeetingTypeList", meetingTypeList);
//        }

//        // ================= DELETE =================
//        //[HttpPost]
//        //[ValidateAntiForgeryToken]
//        public IActionResult Delete(int id)
//        {
//            int userID = GetUserID();
//            if (userID == 0)
//                return RedirectToAction("Login", "Auth");

//            using (SqlConnection con = new SqlConnection(
//                _configuration.GetConnectionString("DefaultConnection")))
//            {
//                SqlCommand cmd = new SqlCommand("PR_MOM_MeetingType_DeleteByPK", con);
//                cmd.CommandType = CommandType.StoredProcedure;
//                cmd.Parameters.AddWithValue("@MeetingTypeID", id);
//                cmd.Parameters.AddWithValue("@UserID", userID);

//                con.Open();
//                cmd.ExecuteNonQuery();
//            }

//            TempData["Danger"] = "Meeting Type deleted successfully!";
//            return RedirectToAction("List");
//        }
//    }
//}



using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using MOM_1.Models;
using System.Data;

namespace MOM_1.Controllers
{
    public class MeetingTypeController : Controller
    {
        private readonly IConfiguration _configuration;

        public MeetingTypeController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        private int GetUserID()
        {
            return HttpContext.Session.GetInt32("UserID") ?? 0;
        }

        // ================= INDEX =================
        public IActionResult Index(int? id)
        {
            int userID = GetUserID();
            if (userID == 0)
                return RedirectToAction("Login", "Auth");

            if (id == null)
                return View("MeetingTypeCUD", new MOM_MeetingType());

            MOM_MeetingType meetingType = new MOM_MeetingType();

            using (SqlConnection con = new SqlConnection(
                _configuration.GetConnectionString("DefaultConnection")))
            {
                SqlCommand cmd = new SqlCommand("PR_MOM_MeetingType_SelectByPK", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MeetingTypeID", id);
                cmd.Parameters.AddWithValue("@UserID", userID);

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    meetingType.MeetingTypeID = Convert.ToInt32(reader["MeetingTypeID"]);
                    meetingType.MeetingTypeName = reader["MeetingTypeName"]?.ToString();
                    meetingType.Remarks = reader["Remarks"] == DBNull.Value
                                                    ? null
                                                    : reader["Remarks"].ToString();
                }
                reader.Close();
            }

            return View("MeetingTypeCUD", meetingType);
        }

        // ================= SAVE =================
        [HttpPost]
        public IActionResult Save(MOM_MeetingType model)
        {
            int userID = GetUserID();
            if (userID == 0)
                return RedirectToAction("Login", "Auth");

            if (string.IsNullOrWhiteSpace(model.MeetingTypeName))
                ModelState.AddModelError("MeetingTypeName", "Meeting Type Name cannot be empty");

            if (!ModelState.IsValid)
                return View("MeetingTypeCUD", model);

            using (SqlConnection con = new SqlConnection(
                _configuration.GetConnectionString("DefaultConnection")))
            {
                SqlCommand cmd;

                if (model.MeetingTypeID == 0)
                {
                    cmd = new SqlCommand("PR_MOM_MeetingType_Insert", con);
                }
                else
                {
                    cmd = new SqlCommand("PR_MOM_MeetingType_UpdateByPK", con);
                    cmd.Parameters.AddWithValue("@MeetingTypeID", model.MeetingTypeID);
                }

                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MeetingTypeName", model.MeetingTypeName);
                cmd.Parameters.AddWithValue("@Remarks",
                    string.IsNullOrWhiteSpace(model.Remarks)
                        ? (object)DBNull.Value : model.Remarks);
                cmd.Parameters.AddWithValue("@UserID", userID);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }

            if (model.MeetingTypeID == 0)
                TempData["Success"] = "Meeting Type added successfully!";
            else
                TempData["Warning"] = "Meeting Type updated successfully!";

            return RedirectToAction("List");
        }

        // ================= LIST =================
        public IActionResult List()
        {
            int userID = GetUserID();
            if (userID == 0)
                return RedirectToAction("Login", "Auth");

            List<MOM_MeetingType> meetingTypeList = new List<MOM_MeetingType>();

            using (SqlConnection sqlConnection = new SqlConnection(
                _configuration.GetConnectionString("DefaultConnection")))
            {
                SqlCommand cmd = new SqlCommand("PR_MOM_MeetingType_SelectAll", sqlConnection);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UserID", userID);

                sqlConnection.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    meetingTypeList.Add(new MOM_MeetingType
                    {
                        MeetingTypeID = Convert.ToInt32(reader["MeetingTypeID"]),
                        MeetingTypeName = reader["MeetingTypeName"]?.ToString(),
                        Remarks = reader["Remarks"] == DBNull.Value
                                            ? null : reader["Remarks"].ToString(),
                        Created = Convert.ToDateTime(reader["Created"]),
                        Modified = Convert.ToDateTime(reader["Modified"])
                    });
                }

                reader.Close();
                sqlConnection.Close();
            }

            return View("MeetingTypeList", meetingTypeList);
        }

        // ================= DELETE =================
        [HttpPost]
        public IActionResult Delete(int id)
        {
            int userID = GetUserID();
            if (userID == 0)
                return RedirectToAction("Login", "Auth");

            using (SqlConnection con = new SqlConnection(
                _configuration.GetConnectionString("DefaultConnection")))
            {
                SqlCommand cmd = new SqlCommand("PR_MOM_MeetingType_DeleteByPK", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MeetingTypeID", id);
                cmd.Parameters.AddWithValue("@UserID", userID);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }

            TempData["Danger"] = "Meeting Type deleted successfully!";
            return RedirectToAction("List");
        }
    }
}
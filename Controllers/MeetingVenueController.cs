using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using MOM_1.Models;
using System.Data;

namespace MOM_1.Controllers
{
    public class MeetingVenueController : Controller
    {
        private readonly IConfiguration _configuration;

        public MeetingVenueController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        private int GetUserID()
        {
            return HttpContext.Session.GetInt32("UserID") ?? 0;
        }

        //==================== LIST ====================
        public IActionResult List()
        {
            int userID = GetUserID();

            if (userID == 0)
                return RedirectToAction("Login", "Auth");

            List<MOM_MeetingVenue> venueList = new List<MOM_MeetingVenue>();

            using (SqlConnection con = new SqlConnection(
                _configuration.GetConnectionString("DefaultConnection")))
            {
                SqlCommand cmd = new SqlCommand("PR_MOM_MeetingVenue_SelectAll", con);

                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UserID", userID);

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    MOM_MeetingVenue venue = new MOM_MeetingVenue
                    {
                        MeetingVenueID = Convert.ToInt32(reader["MeetingVenueID"]),
                        MeetingVenueName = reader["MeetingVenueName"].ToString(),
                        Created = Convert.ToDateTime(reader["Created"]),
                        Modified = Convert.ToDateTime(reader["Modified"])
                    };

                    venueList.Add(venue);
                }

                reader.Close();
            }

            return View("MeetingVenueList", venueList);
        }

        //==================== INDEX ====================
        public IActionResult Index(int? id)
        {
            int userID = GetUserID();

            if (userID == 0)
                return RedirectToAction("Login", "Auth");

            if (id == null)
            {
                return View("MeetingVenueCUD", new MOM_MeetingVenue());
            }

            MOM_MeetingVenue model = new MOM_MeetingVenue();

            using (SqlConnection con = new SqlConnection(
                _configuration.GetConnectionString("DefaultConnection")))
            {
                SqlCommand cmd = new SqlCommand("PR_MOM_MeetingVenue_SelectByPK", con);

                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MeetingVenueID", id);
                cmd.Parameters.AddWithValue("@UserID", userID);

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    model.MeetingVenueID = Convert.ToInt32(reader["MeetingVenueID"]);
                    model.MeetingVenueName = reader["MeetingVenueName"].ToString();
                }

                reader.Close();
            }

            return View("MeetingVenueCUD", model);
        }

        //==================== SAVE ====================
        [HttpPost]
        public IActionResult Save(MOM_MeetingVenue model)
        {
            int userID = GetUserID();

            if (userID == 0)
                return RedirectToAction("Login", "Auth");

            if (string.IsNullOrWhiteSpace(model.MeetingVenueName))
            {
                ModelState.AddModelError("MeetingVenueName", "Venue Name cannot be empty");
            }

            if (!ModelState.IsValid)
            {
                return View("MeetingVenueCUD", model);
            }

            using (SqlConnection con = new SqlConnection(
                _configuration.GetConnectionString("DefaultConnection")))
            {
                SqlCommand cmd;

                if (model.MeetingVenueID == 0)
                {
                    cmd = new SqlCommand("PR_MOM_MeetingVenue_Insert", con);
                }
                else
                {
                    cmd = new SqlCommand("PR_MOM_MeetingVenue_UpdateByPK", con);
                    cmd.Parameters.AddWithValue("@MeetingVenueID", model.MeetingVenueID);
                }

                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@MeetingVenueName", model.MeetingVenueName);
                cmd.Parameters.AddWithValue("@UserID", userID);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            if (model.MeetingVenueID == 0)
                TempData["Success"] = "Meeting Venue added successfully!";
            else
                TempData["Warning"] = "Meeting Venue updated successfully!";

            return RedirectToAction("List");
        }

        //==================== DELETE ====================
        public IActionResult Delete(int id)
        {
            int userID = GetUserID();

            if (userID == 0)
                return RedirectToAction("Login", "Auth");

            using (SqlConnection con = new SqlConnection(
                _configuration.GetConnectionString("DefaultConnection")))
            {
                SqlCommand cmd = new SqlCommand(
                    "PR_MOM_MeetingVenue_DeleteByPK", con);

                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MeetingVenueID", id);
                cmd.Parameters.AddWithValue("@UserID", userID);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            TempData["Danger"] = "Meeting Venue deleted successfully!";

            return RedirectToAction("List");
        }
    }
}
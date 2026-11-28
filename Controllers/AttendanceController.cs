using ClosedXML.Excel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using MOM_1.Models;
using System.Data;

namespace MOM_1.Controllers
{
    public class AttendanceController : Controller
    {
        private readonly IConfiguration _configuration;

        public AttendanceController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        private List<MOM_Attendance> FetchData(
            DateTime? startDate, DateTime? endDate, string? searchText, int userId)
        {
            List<MOM_Attendance> list = new List<MOM_Attendance>();

            using (SqlConnection con = new SqlConnection(
                _configuration.GetConnectionString("DefaultConnection")))
            {
                SqlCommand cmd = new SqlCommand("PR_MOM_Attendance_Report", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@StartDate",
                    startDate ?? new DateTime(1753, 1, 1));

                cmd.Parameters.AddWithValue("@EndDate",
                    endDate.HasValue ? endDate.Value.Date.AddDays(1).AddSeconds(-1) : new DateTime(9999, 12, 31));

                cmd.Parameters.AddWithValue("@UserID", userId);

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    list.Add(new MOM_Attendance
                    {
                        MeetingDate = Convert.ToDateTime(reader["MeetingDate"]),
                        MeetingTypeName = reader["MeetingTypeName"]?.ToString() ?? "",
                        MeetingVenueName = reader["MeetingVenueName"]?.ToString() ?? "",
                        DepartmentName = reader["DepartmentName"]?.ToString() ?? "",
                        StaffName = reader["StaffName"]?.ToString() ?? "",
                        StaffEmail = reader["EmailAddress"]?.ToString() ?? "",
                        IsPresent = Convert.ToBoolean(reader["IsPresent"]),
                        Remarks = reader["Remarks"] != DBNull.Value ? reader["Remarks"].ToString() : null
                    });
                }
            }

            // Search filter
            if (!string.IsNullOrWhiteSpace(searchText))
            {
                string lower = searchText.ToLower().Trim();
                list = list.Where(x =>
                    x.StaffName.ToLower().Contains(lower) ||
                    x.DepartmentName.ToLower().Contains(lower) ||
                    x.MeetingTypeName.ToLower().Contains(lower) ||
                    x.MeetingVenueName.ToLower().Contains(lower) ||
                    x.StaffEmail.ToLower().Contains(lower)
                ).ToList();
            }

            return list;
        }

        // ================= REPORT =================
        public IActionResult Report(DateTime? startDate, DateTime? endDate, string? searchText)
        {
            int? userId = HttpContext.Session.GetInt32("UserID");
            if (userId == null)
                return RedirectToAction("Login", "Auth");

            var list = FetchData(startDate, endDate, searchText, userId.Value);

            ViewBag.SearchText = searchText;
            ViewBag.StartDate = startDate?.ToString("yyyy-MM-dd");
            ViewBag.EndDate = endDate?.ToString("yyyy-MM-dd");

            return View("AttendanceReport", list);
        }

        // ================= EXPORT TO EXCEL =================
        public IActionResult ExportToExcel(DateTime? startDate, DateTime? endDate, string? searchText)
        {
            int? userId = HttpContext.Session.GetInt32("UserID");
            if (userId == null)
                return RedirectToAction("Login", "Auth");

            var list = FetchData(startDate, endDate, searchText, userId.Value);

            using (var workbook = new XLWorkbook())
            {
                var ws = workbook.Worksheets.Add("Attendance Report");

                // Header
                ws.Cell(1, 1).Value = "Meeting Date";
                ws.Cell(1, 2).Value = "Meeting Type";
                ws.Cell(1, 3).Value = "Venue";
                ws.Cell(1, 4).Value = "Department";
                ws.Cell(1, 5).Value = "Staff Name";
                ws.Cell(1, 6).Value = "Email";
                ws.Cell(1, 7).Value = "Status";
                ws.Cell(1, 8).Value = "Remarks";

                var headerRow = ws.Range("A1:H1");
                headerRow.Style.Font.Bold = true;
                headerRow.Style.Fill.BackgroundColor = XLColor.DarkBlue;
                headerRow.Style.Font.FontColor = XLColor.White;

                int row = 2;
                foreach (var item in list)
                {
                    ws.Cell(row, 1).Value = item.MeetingDate.ToString("dd-MMM-yyyy");
                    ws.Cell(row, 2).Value = item.MeetingTypeName;
                    ws.Cell(row, 3).Value = item.MeetingVenueName;
                    ws.Cell(row, 4).Value = item.DepartmentName;
                    ws.Cell(row, 5).Value = item.StaffName;
                    ws.Cell(row, 6).Value = item.StaffEmail;
                    ws.Cell(row, 7).Value = item.IsPresent ? "Present" : "Absent";
                    ws.Cell(row, 8).Value = item.Remarks ?? "";

                    ws.Cell(row, 7).Style.Font.FontColor =
                        item.IsPresent ? XLColor.Green : XLColor.Red;

                    row++;
                }

                ws.Cell(row + 1, 1).Value = "Total Records:";
                ws.Cell(row + 1, 2).Value = list.Count;
                ws.Cell(row + 2, 1).Value = "Present:";
                ws.Cell(row + 2, 2).Value = list.Count(x => x.IsPresent);
                ws.Cell(row + 3, 1).Value = "Absent:";
                ws.Cell(row + 3, 2).Value = list.Count(x => !x.IsPresent);

                ws.Cell(row + 1, 1).Style.Font.Bold = true;
                ws.Cell(row + 2, 1).Style.Font.Bold = true;
                ws.Cell(row + 3, 1).Style.Font.Bold = true;

                ws.Columns().AdjustToContents();

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    return File(
                        stream.ToArray(),
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        $"AttendanceReport_{DateTime.Now:ddMMyyyy}.xlsx"
                    );
                }
            }
        }
    }
}
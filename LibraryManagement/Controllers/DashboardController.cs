using LibraryManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.AspNetCore.Authorization;

namespace LibraryManagement.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly IConfiguration _configuration;

        public DashboardController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public IActionResult Index()
        {
            DashboardModel dashboard = new DashboardModel();

            string? connectionString =
                _configuration.GetConnectionString("DefaultConnection");

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                SqlCommand cmd1 =
                    new SqlCommand("SELECT COUNT(*) FROM Books12", con);

                dashboard.TotalBooks = (int)cmd1.ExecuteScalar();

                SqlCommand cmd2 =
                    new SqlCommand("SELECT COUNT(*) FROM Students", con);

                dashboard.TotalStudents = (int)cmd2.ExecuteScalar();

                SqlCommand cmd3 =
                    new SqlCommand("SELECT COUNT(*) FROM Librarians", con);

                dashboard.TotalLibrarians = (int)cmd3.ExecuteScalar();

                SqlCommand cmd4 =
                    new SqlCommand("SELECT COUNT(*) FROM BorrowRecords12", con);

                dashboard.TotalBorrowRecords = (int)cmd4.ExecuteScalar();
            }

            return View(dashboard);
        }
    }
}
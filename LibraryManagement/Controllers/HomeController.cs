using LibraryManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.AspNetCore.Authorization;

namespace LibraryManagement.Controllers
{
    [AllowAnonymous]
    public class HomeController : Controller
    {
        private readonly IConfiguration _configuration;

        public HomeController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public IActionResult Index()
        {
            DashboardModel model = new DashboardModel();

            string? connectionString =
                _configuration.GetConnectionString("DefaultConnection");

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                model.TotalBooks =
                    (int)new SqlCommand("SELECT COUNT(*) FROM Books12", con).ExecuteScalar();

                model.TotalStudents =
                    (int)new SqlCommand("SELECT COUNT(*) FROM Students", con).ExecuteScalar();

                model.TotalLibrarians =
                    (int)new SqlCommand("SELECT COUNT(*) FROM Librarians", con).ExecuteScalar();

                model.TotalBorrowRecords =
                    (int)new SqlCommand("SELECT COUNT(*) FROM BorrowRecords12", con).ExecuteScalar();

                model.TotalMagazines =
    (int)new SqlCommand("SELECT COUNT(*) FROM Magazines", con).ExecuteScalar();
            }

            return View(model);
        }
    }
}
using LibraryManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using LibraryManagement.ViewModels;
using Microsoft.AspNetCore.Authorization;
namespace LibraryManagement.Controllers
{
    [Authorize(Roles = "Admin,Librarian")]
    public class MagazineController : Controller
    {
        private readonly IConfiguration _configuration;

        public MagazineController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // Display Magazines
        public IActionResult Index(string? searchTerm, int page = 1)
{
    var viewModel = new MagazineIndexViewModel
    {
        SearchTerm = searchTerm,
        CurrentPage = page < 1 ? 1 : page
    };

    string connectionString = _configuration.GetConnectionString("DefaultConnection");

    using SqlConnection con = new SqlConnection(connectionString);

    con.Open();

    string searchCondition = "";

    if (!string.IsNullOrWhiteSpace(searchTerm))
    {
        searchCondition = @" WHERE Title LIKE @Search
                             OR Publisher LIKE @Search
                             OR Category LIKE @Search";
    }

    // Count records
    string countQuery = $"SELECT COUNT(*) FROM Magazines {searchCondition}";

    using (SqlCommand countCmd = new SqlCommand(countQuery, con))
    {
        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            countCmd.Parameters.AddWithValue("@Search", $"%{searchTerm}%");
        }

        int totalRecords = (int)countCmd.ExecuteScalar();

        viewModel.TotalPages =
            (int)Math.Ceiling((double)totalRecords / viewModel.PageSize);
    }

    if (viewModel.CurrentPage > viewModel.TotalPages &&
        viewModel.TotalPages > 0)
    {
        viewModel.CurrentPage = viewModel.TotalPages;
    }

    int offset = (viewModel.CurrentPage - 1) * viewModel.PageSize;

    string dataQuery = $@"
        SELECT *
        FROM Magazines
        {searchCondition}
        ORDER BY MagazineId
        OFFSET @Offset ROWS
        FETCH NEXT @PageSize ROWS ONLY";

    using (SqlCommand cmd = new SqlCommand(dataQuery, con))
    {
        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            cmd.Parameters.AddWithValue("@Search", $"%{searchTerm}%");
        }

        cmd.Parameters.AddWithValue("@Offset", offset);
        cmd.Parameters.AddWithValue("@PageSize", viewModel.PageSize);

        using SqlDataReader reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            viewModel.Magazines.Add(new MagazineModel
            {
                MagazineId = Convert.ToInt32(reader["MagazineId"]),
                Title = reader["Title"].ToString(),
                Publisher = reader["Publisher"].ToString(),
                Category = reader["Category"].ToString(),
                PublishDate = Convert.ToDateTime(reader["PublishDate"]),
                Quantity = Convert.ToInt32(reader["Quantity"])
            });
        }
    }

    return View(viewModel);
}

        // Create (GET)
        public IActionResult Create()
        {
            return View();
        }

        // Create (POST)
        [HttpPost]
        public IActionResult Create(MagazineModel magazine)
        {
            if (!ModelState.IsValid)
                return View(magazine);

            string? connectionString = _configuration.GetConnectionString("DefaultConnection");

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"INSERT INTO Magazines
                                (Title, Publisher, Category, PublishDate, Quantity)
                                VALUES
                                (@Title,@Publisher,@Category,@PublishDate,@Quantity)";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@Title", magazine.Title);
                cmd.Parameters.AddWithValue("@Publisher", magazine.Publisher);
                cmd.Parameters.AddWithValue("@Category", magazine.Category);
                cmd.Parameters.AddWithValue("@PublishDate", magazine.PublishDate);
                cmd.Parameters.AddWithValue("@Quantity", magazine.Quantity);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            return RedirectToAction("Index");
        }

        // Edit (GET)
        public IActionResult Edit(int id)
        {
            MagazineModel magazine = new MagazineModel();

            string? connectionString = _configuration.GetConnectionString("DefaultConnection");

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Magazines WHERE MagazineId=@Id";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Id", id);

                con.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    magazine.MagazineId = Convert.ToInt32(reader["MagazineId"]);
                    magazine.Title = reader["Title"].ToString();
                    magazine.Publisher = reader["Publisher"].ToString();
                    magazine.Category = reader["Category"].ToString();
                    magazine.PublishDate = Convert.ToDateTime(reader["PublishDate"]);
                    magazine.Quantity = Convert.ToInt32(reader["Quantity"]);
                }
            }

            return View(magazine);
        }

        // Edit (POST)
        [HttpPost]
        public IActionResult Edit(MagazineModel magazine)
        {
            if (!ModelState.IsValid)
                return View(magazine);

            string? connectionString = _configuration.GetConnectionString("DefaultConnection");

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"UPDATE Magazines
                                 SET Title=@Title,
                                     Publisher=@Publisher,
                                     Category=@Category,
                                     PublishDate=@PublishDate,
                                     Quantity=@Quantity
                                 WHERE MagazineId=@Id";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@Id", magazine.MagazineId);
                cmd.Parameters.AddWithValue("@Title", magazine.Title);
                cmd.Parameters.AddWithValue("@Publisher", magazine.Publisher);
                cmd.Parameters.AddWithValue("@Category", magazine.Category);
                cmd.Parameters.AddWithValue("@PublishDate", magazine.PublishDate);
                cmd.Parameters.AddWithValue("@Quantity", magazine.Quantity);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            return RedirectToAction("Index");
        }

        // Delete (GET)
        public IActionResult Delete(int id)
        {
            MagazineModel magazine = new MagazineModel();

            string? connectionString = _configuration.GetConnectionString("DefaultConnection");

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Magazines WHERE MagazineId=@Id";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Id", id);

                con.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    magazine.MagazineId = Convert.ToInt32(reader["MagazineId"]);
                    magazine.Title = reader["Title"].ToString();
                    magazine.Publisher = reader["Publisher"].ToString();
                    magazine.Category = reader["Category"].ToString();
                    magazine.PublishDate = Convert.ToDateTime(reader["PublishDate"]);
                    magazine.Quantity = Convert.ToInt32(reader["Quantity"]);
                }
            }

            return View(magazine);
        }

        // Delete (POST)
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            string? connectionString = _configuration.GetConnectionString("DefaultConnection");

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "DELETE FROM Magazines WHERE MagazineId=@Id";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Id", id);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            return RedirectToAction("Index");
        }
    }
}
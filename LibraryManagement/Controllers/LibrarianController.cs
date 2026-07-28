using LibraryManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using LibraryManagement.ViewModels;
using Microsoft.AspNetCore.Authorization;
namespace LibraryManagement.Controllers
{
    [Authorize(Roles = "Admin")]
    public class LibrarianController : Controller
    {

        private readonly IConfiguration _configuration;

        public LibrarianController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // Index
        public IActionResult Index(string? searchTerm, int page = 1)
{
    if (page < 1)
        page = 1;

    int pageSize = 5;
    int offset = (page - 1) * pageSize;

    var librarians = new List<LibrarianModel>();

    int totalRecords = 0;

    string? connectionString = _configuration.GetConnectionString("DefaultConnection");

    using SqlConnection con = new SqlConnection(connectionString);

    con.Open();

    // Count Records
    string countQuery = @"SELECT COUNT(*)
                          FROM Librarians
                          WHERE (@SearchTerm IS NULL
                                 OR Name LIKE '%' + @SearchTerm + '%')";

    using (SqlCommand countCmd = new SqlCommand(countQuery, con))
    {
        countCmd.Parameters.AddWithValue(
            "@SearchTerm",
            (object?)searchTerm ?? DBNull.Value);

        totalRecords = (int)countCmd.ExecuteScalar();
    }

    // Fetch Data
    string dataQuery = @"
        SELECT *
        FROM Librarians
        WHERE (@SearchTerm IS NULL
               OR Name LIKE '%' + @SearchTerm + '%')
        ORDER BY LibrarianId
        OFFSET @Offset ROWS
        FETCH NEXT @PageSize ROWS ONLY";

    using (SqlCommand cmd = new SqlCommand(dataQuery, con))
    {
        cmd.Parameters.AddWithValue(
            "@SearchTerm",
            (object?)searchTerm ?? DBNull.Value);

        cmd.Parameters.AddWithValue("@Offset", offset);
        cmd.Parameters.AddWithValue("@PageSize", pageSize);

        using SqlDataReader reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            librarians.Add(new LibrarianModel
            {
                LibrarianId = Convert.ToInt32(reader["LibrarianId"]),
                Name = reader["Name"].ToString(),
                Age = Convert.ToInt32(reader["Age"]),
                Phone = reader["Phone"].ToString()
            });
        }
    }

    var viewModel = new LibrarianIndexViewModel
    {
        Librarians = librarians,
        SearchTerm = searchTerm,
        CurrentPage = page,
        PageSize = pageSize,
        TotalPages = (int)Math.Ceiling((double)totalRecords / pageSize)
    };

    return View(viewModel);
}
        // Create (GET)
        public IActionResult Create()
        {
            return View();
        }

        // Create (POST)
        [HttpPost]
        public IActionResult Create(LibrarianModel librarian)
        {
            string? connectionString = _configuration.GetConnectionString("DefaultConnection");

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"INSERT INTO Librarians(Name,Age,Phone)
                                 VALUES(@Name,@Age,@Phone)";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@Name", librarian.Name);
                cmd.Parameters.AddWithValue("@Age", librarian.Age);
                cmd.Parameters.AddWithValue("@Phone", librarian.Phone);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            return RedirectToAction("Index");
        }

        // Edit (GET)
        public IActionResult Edit(int id)
        {
            LibrarianModel librarian = new LibrarianModel();

            string? connectionString = _configuration.GetConnectionString("DefaultConnection");

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT * FROM Librarians WHERE LibrarianId=@Id", con);

                cmd.Parameters.AddWithValue("@Id", id);

                con.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    librarian.LibrarianId = Convert.ToInt32(reader["LibrarianId"]);
                    librarian.Name = reader["Name"].ToString();
                    librarian.Age = Convert.ToInt32(reader["Age"]);
                    librarian.Phone = reader["Phone"].ToString();
                }
            }

            return View(librarian);
        }

        // Edit (POST)
        [HttpPost]
        public IActionResult Edit(LibrarianModel librarian)
        {
            string? connectionString = _configuration.GetConnectionString("DefaultConnection");

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"UPDATE Librarians
                                 SET Name=@Name,
                                     Age=@Age,
                                     Phone=@Phone
                                 WHERE LibrarianId=@Id";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@Id", librarian.LibrarianId);
                cmd.Parameters.AddWithValue("@Name", librarian.Name);
                cmd.Parameters.AddWithValue("@Age", librarian.Age);
                cmd.Parameters.AddWithValue("@Phone", librarian.Phone);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            return RedirectToAction("Index");
        }

        // Delete (GET)
        public IActionResult Delete(int id)
        {
            LibrarianModel librarian = new LibrarianModel();

            string? connectionString = _configuration.GetConnectionString("DefaultConnection");

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT * FROM Librarians WHERE LibrarianId=@Id", con);

                cmd.Parameters.AddWithValue("@Id", id);

                con.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    librarian.LibrarianId = Convert.ToInt32(reader["LibrarianId"]);
                    librarian.Name = reader["Name"].ToString();
                    librarian.Age = Convert.ToInt32(reader["Age"]);
                    librarian.Phone = reader["Phone"].ToString();
                }
            }

            return View(librarian);
        }

        // Delete (POST)
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            string? connectionString = _configuration.GetConnectionString("DefaultConnection");

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(
                    "DELETE FROM Librarians WHERE LibrarianId=@Id", con);

                cmd.Parameters.AddWithValue("@Id", id);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            return RedirectToAction("Index");
        }
    }
}
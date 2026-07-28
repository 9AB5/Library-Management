using LibraryManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using LibraryManagement.ViewModels;
using Microsoft.AspNetCore.Authorization;

namespace LibraryManagement.Controllers
{
    [Authorize(Roles = "Admin,Librarian")]
    public class StudentController : Controller
    {
        private readonly IConfiguration _configuration;

        public StudentController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // Display Students
        public IActionResult Index(string? searchTerm, int page = 1)
{
    var viewModel = new StudentIndexViewModel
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
        searchCondition = @" WHERE Student_Name LIKE @Search
                             OR Email LIKE @Search
                             OR Phone_Number LIKE @Search";
    }

    // Count total records
    string countQuery = $"SELECT COUNT(*) FROM Students {searchCondition}";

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
        FROM Students
        {searchCondition}
        ORDER BY StudentId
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
            viewModel.Students.Add(new StudentModel
            {
                StudentId = Convert.ToInt32(reader["StudentId"]),
                StudentName = reader["Student_Name"].ToString(),
                Email = reader["Email"].ToString(),
                Phone = reader["Phone_Number"].ToString()
            });
        }
    }

    return View(viewModel);
}
        // Create Student (GET)
        public IActionResult Create()
        {
            return View();
        }

        // Create Student (POST)
        [HttpPost]
        public IActionResult Create(StudentModel student)
        {
            string connectionString = _configuration.GetConnectionString("DefaultConnection");

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "INSERT INTO Students (Student_Name, Email, Phone_Number) VALUES (@StudentName, @Email, @Phone)";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@StudentName", student.StudentName);
                cmd.Parameters.AddWithValue("@Email", student.Email);
                cmd.Parameters.AddWithValue("@Phone", student.Phone);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }

            return RedirectToAction("Index");
        }

        // Edit Student (GET)
        public IActionResult Edit(int id)
        {
            StudentModel student = new StudentModel();

            string connectionString = _configuration.GetConnectionString("DefaultConnection");

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Students WHERE StudentId=@StudentId";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@StudentId", id);

                con.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    student.StudentId = Convert.ToInt32(reader["StudentId"]);
                    student.StudentName = reader["Student_Name"].ToString();
                    student.Email = reader["Email"].ToString();
                    student.Phone = reader["Phone_Number"].ToString();
                }

                con.Close();
            }

            return View(student);
        }

        // Edit Student (POST)
        [HttpPost]
        public IActionResult Edit(StudentModel student)
        {
            string connectionString = _configuration.GetConnectionString("DefaultConnection");

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"UPDATE Students
                                 SET Student_Name=@StudentName,
                                     Email=@Email,
                                     Phone_Number=@Phone
                                 WHERE StudentId=@StudentId";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@StudentId", student.StudentId);
                cmd.Parameters.AddWithValue("@StudentName", student.StudentName);
                cmd.Parameters.AddWithValue("@Email", student.Email);
                cmd.Parameters.AddWithValue("@Phone", student.Phone);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }

            return RedirectToAction("Index");
        }

        // Delete Student (GET)
        public IActionResult Delete(int id)
        {
            StudentModel student = new StudentModel();

            string connectionString = _configuration.GetConnectionString("DefaultConnection");

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Students WHERE StudentId=@StudentId";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@StudentId", id);

                con.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    student.StudentId = Convert.ToInt32(reader["StudentId"]);
                    student.StudentName = reader["Student_Name"].ToString();
                    student.Email = reader["Email"].ToString();
                    student.Phone = reader["Phone_Number"].ToString();
                }

                con.Close();
            }

            return View(student);
        }

        // Delete Student (POST)
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            string connectionString = _configuration.GetConnectionString("DefaultConnection");

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "DELETE FROM Students WHERE StudentId=@StudentId";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@StudentId", id);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }

            return RedirectToAction("Index");
        }
    }
}
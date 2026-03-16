using Microsoft.AspNetCore.Mvc;
using System.Data.SqlClient;
using StudentApi.Models;

namespace StudentApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentController : ControllerBase
    {
        private readonly IConfiguration _config;

        public StudentController(IConfiguration config)
        {
            _config = config;
        }

        private string GetConnection()
        {
            return _config.GetConnectionString("DefaultConnection");
        }


        // ================= GET ALL =================

        [HttpGet]
        public IActionResult GetAll()
        {
            List<Student> list = new();

            using SqlConnection con =
                new SqlConnection(GetConnection());

            SqlCommand cmd =
                new SqlCommand("SELECT * FROM Students", con);

            con.Open();

            SqlDataReader r = cmd.ExecuteReader();

            while (r.Read())
            {
                list.Add(new Student
                {
                    Id = (int)r["Id"],
                    Name = r["Name"].ToString(),
                    Age = (int)r["Age"]
                });
            }

            return Ok(list);
        }


        // ================= INSERT =================

        [HttpPost]
        public IActionResult Insert(Student s)
        {
            using SqlConnection con =
                new SqlConnection(GetConnection());

            SqlCommand cmd =
                new SqlCommand(
                    "INSERT INTO Students(Name,Age) VALUES(@n,@a)",
                    con);

            cmd.Parameters.AddWithValue("@n", s.Name);
            cmd.Parameters.AddWithValue("@a", s.Age);

            con.Open();
            cmd.ExecuteNonQuery();

            return Ok("Inserted");
        }


        // ================= UPDATE =================

        [HttpPut("{id}")]
        public IActionResult Update(int id, Student s)
        {
            using SqlConnection con =
                new SqlConnection(GetConnection());

            SqlCommand cmd =
                new SqlCommand(
                    "UPDATE Students SET Name=@n, Age=@a WHERE Id=@id",
                    con);

            cmd.Parameters.AddWithValue("@n", s.Name);
            cmd.Parameters.AddWithValue("@a", s.Age);
            cmd.Parameters.AddWithValue("@id", id);

            con.Open();
            cmd.ExecuteNonQuery();

            return Ok("Updated");
        }


        // ================= DELETE =================

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            using SqlConnection con =
                new SqlConnection(GetConnection());

            SqlCommand cmd =
                new SqlCommand(
                    "DELETE FROM Students WHERE Id=@id",
                    con);

            cmd.Parameters.AddWithValue("@id", id);

            con.Open();
            cmd.ExecuteNonQuery();

            return Ok("Deleted");
        }
    }
}
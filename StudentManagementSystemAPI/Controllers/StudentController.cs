
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using StudentManagementSystemAPI.Models;
using System.Reflection;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Xml.Linq;

namespace StudentManagementSystemAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private IActionResult ValidateStudent(int sid, string sname, string course, int fees, string mobile)
        {
            if (sid <= 0)
            {
                return BadRequest("Student Id must be greater than zero");
            }
            if (string.IsNullOrWhiteSpace(sname))
            {
                return BadRequest("Student name is required");
            }
            if (string.IsNullOrWhiteSpace(course))
            {
                return BadRequest("Course is required");
            }
            if (fees < 0)
            {
                return BadRequest("Fees cannot be negative");
            }
            if (string.IsNullOrWhiteSpace(mobile))
            {
                return BadRequest("Mobile number is required");
            }
            if (!System.Text.RegularExpressions.Regex.IsMatch(mobile, @"^[0-9]{10}$"))
            {
                return BadRequest("Mobile number must contain exactly 10 digits");
            }

            return null;
        }

        String connectionString = "data source=LAPTOP-JLH4S7EJ\\SQLEXPRESS;initial catalog=StudentDB;integrated security=sspi;trustservercertificate=True";

        [HttpPost]
        public IActionResult AddStudentDetails(int sid, string sname, string course, int fees, string mobile)
        {
            try
            {
                var validation = ValidateStudent(sid, sname, course, fees, mobile);

                if (validation != null)
                    return validation;

                using (SqlConnection cn = new SqlConnection(connectionString))
                {
                    cn.Open();

                    string qry = "insert into Student values(@Sid,@Sname,@Course,@Fees,@Mobile)";

                    using (SqlCommand cmd = new SqlCommand(qry, cn))
                    {
                        cmd.Parameters.AddWithValue("@Sid", sid);
                        cmd.Parameters.AddWithValue("@Sname", sname);
                        cmd.Parameters.AddWithValue("@Course", course);
                        cmd.Parameters.AddWithValue("@Fees", fees);
                        cmd.Parameters.AddWithValue("@Mobile", mobile);

                        int c = cmd.ExecuteNonQuery();

                        if (c != 0)
                        {
                            return Ok("Details Added Successfully");
                        }
                        else
                            return BadRequest("Failed");
                    }
                }
            }
            catch (SqlException ex)
            {
                return StatusCode(500, "Database Error: " + ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Internal Server Error: " + ex.Message);
            }
        }

        [HttpPatch("{id}")]
        public IActionResult UpdatePartialDetails(int id, string course, int fees)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest("Student Id must be greater than zero");
                }

                if (string.IsNullOrWhiteSpace(course))
                {
                    return BadRequest("Course is required");
                }

                if (fees < 0)
                {
                    return BadRequest("Fees cannot be negative");
                }

                using (SqlConnection cn = new SqlConnection(connectionString))
                {
                    cn.Open();

                    string qry = "Update Student set course=@course,fees=@fees where sid=@sid";

                    using (SqlCommand cmd = new SqlCommand(qry, cn))
                    {
                        cmd.Parameters.AddWithValue("@Sid", id);
                        cmd.Parameters.AddWithValue("@course", course);
                        cmd.Parameters.AddWithValue("@fees", fees);

                        int c = cmd.ExecuteNonQuery();

                        if (c != 0)
                        {
                            return Ok("Details Updated Successfully");
                        }
                        else
                            return NotFound("Student not found");
                    }
                }
            }
            catch (SqlException ex)
            {
                return StatusCode(500, "Database Error: " + ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Internal Server Error: " + ex.Message);
            }
        }


        [HttpPut]
        public IActionResult UpdateEntireDetails(int sid, string sname, string course, int fees, string mobile)
        {
            try
            {
                var validation = ValidateStudent(sid, sname, course, fees, mobile);

                if (validation != null)
                {
                    return validation;
                }

                using (SqlConnection cn = new SqlConnection(connectionString))
                {
                    cn.Open();

                    string checkQry = "Select count(*) from Student where sid=@sid";

                    using (SqlCommand checkCmd = new SqlCommand(checkQry, cn))
                    {
                        checkCmd.Parameters.AddWithValue("@sid", sid);

                        int count = Convert.ToInt32(checkCmd.ExecuteScalar());

                        if (count == 0)
                        {
                            return NotFound("Student ID does not exist. Please enter an existing Student ID.");
                        }
                    }

                    string qry = "Update Student set sname=@sname,course=@course,fees=@fees,mobile=@mobile where sid=@sid";

                    using (SqlCommand cmd = new SqlCommand(qry, cn))
                    {
                        cmd.Parameters.AddWithValue("@Sid", sid);
                        cmd.Parameters.AddWithValue("@Sname", sname);
                        cmd.Parameters.AddWithValue("@course", course);
                        cmd.Parameters.AddWithValue("@fees", fees);
                        cmd.Parameters.AddWithValue("@mobile", mobile);

                        int c = cmd.ExecuteNonQuery();

                        if (c > 0)
                        {
                            return Ok("Details Updated Successfully");
                        }
                        else
                        {
                            return NotFound("Student not found");
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                return StatusCode(500, "Database Error: " + ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Internal Server Error: " + ex.Message);
            }
        }

        [HttpGet]
        public IActionResult DisplayAllDetails()
        {
            try
            {
                using (SqlConnection cn = new SqlConnection(connectionString))
                {
                    cn.Open();

                    string qry = "Select * from Student";

                    using (SqlCommand cmd = new SqlCommand(qry, cn))
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        List<StudentModel> sdm = new List<StudentModel>();

                        while (dr.Read())
                        {
                            StudentModel s = new StudentModel();

                            s.Sid = Convert.ToInt32(dr["Sid"]);
                            s.Sname = Convert.ToString(dr["Sname"]);
                            s.Course = Convert.ToString(dr["Course"]);
                            s.Fees = Convert.ToInt32(dr["Fees"]);
                            s.Mobile = Convert.ToString(dr["Mobile"]);

                            sdm.Add(s);
                        }

                        if (sdm.Count == 0)
                        {
                            return NotFound("No Records Found");
                        }
                        else
                            return Ok(sdm);
                    }
                }
            }
            catch (SqlException ex)
            {
                return StatusCode(500, "Database Error: " + ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Internal Server Error: " + ex.Message);
            }
        }

        [HttpGet("{id}")]
        public IActionResult DisplayDetailsByID(int id)
        {
            try
            {
                using (SqlConnection cn = new SqlConnection(connectionString))
                {
                    cn.Open();

                    string qry = "Select * from Student where sid=@sid";

                    using (SqlCommand cmd = new SqlCommand(qry, cn))
                    {
                        cmd.Parameters.AddWithValue("@sid", id);

                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                StudentModel s = new StudentModel();

                                s.Sid = Convert.ToInt32(dr["Sid"]);
                                s.Sname = Convert.ToString(dr["Sname"]);
                                s.Course = Convert.ToString(dr["Course"]);
                                s.Fees = Convert.ToInt32(dr["Fees"]);
                                s.Mobile = Convert.ToString(dr["Mobile"]);

                                return Ok(s);
                            }
                        }
                    }
                }

                return NotFound("Records are not Found");
            }
            catch (SqlException ex)
            {
                return StatusCode(500, "Database Error: " + ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Internal Server Error: " + ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteData(int id)
        {
            try
            {
                using (SqlConnection cn = new SqlConnection(connectionString))
                {
                    cn.Open();

                    string qry = "delete from Student where sid=@sid";

                    using (SqlCommand cmd = new SqlCommand(qry, cn))
                    {
                        cmd.Parameters.AddWithValue("@sid", id);

                        int c = cmd.ExecuteNonQuery();

                        if (c > 0)
                        {
                            return Ok("Details Deleted Successfully");
                        }
                        else
                            return NotFound("Student not found");
                    }
                }
            }
            catch (SqlException ex)
            {
                return StatusCode(500, "Database Error: " + ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Internal Server Error: " + ex.Message);
            }
        }
    }
}

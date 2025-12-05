using Microsoft.Data.SqlClient;
using System.Data;

namespace WebApplication6.Models
{
    public class EmployeeRepository
    {
        private readonly string? _connectionString; // ✅ Made nullable

        public EmployeeRepository(IConfiguration configuration)
        {
            // ✅ Safely fetch connection string
            _connectionString = configuration.GetConnectionString("getconn");

            if (string.IsNullOrEmpty(_connectionString))
                throw new InvalidOperationException("Connection string 'getconn' is missing or empty.");
        }

        // ================== ADD EMPLOYEE ==================
       
        public void addEmployee(Employee emp)
        {
            SqlConnection con = new SqlConnection(_connectionString);
            SqlCommand com = new SqlCommand("sp_add", con);
            com.CommandType = CommandType.StoredProcedure;
            com.Parameters.AddWithValue("@eid", emp.eid);
            com.Parameters.AddWithValue("@ename", emp.ename);
            com.Parameters.AddWithValue("@esalary", emp.esalary);
            com.Parameters.AddWithValue("@edesig", emp.edesig);
            con.Open();
            com.ExecuteNonQuery();
            con.Close();
        }

        // ================== GET ALL EMPLOYEES ==================
        public List<Employee> getallEmployees()
        {
            var employees = new List<Employee>();

            using (SqlConnection con = new SqlConnection(_connectionString))
            using (SqlCommand com = new SqlCommand("SELECT * FROM Employee", con))
            {
                con.Open();
                using (SqlDataReader reader = com.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        employees.Add(new Employee
                        {
                            eid = Convert.ToInt32(reader["eid"]),
                            ename = reader["ename"].ToString(),
                            esalary = Convert.ToDouble(reader["esalary"]),
                            edesig = reader["edesig"].ToString()
                        });
                    }
                }
            }

            return employees;
        }

        // ================== UPDATE EMPLOYEE ==================
        public void updateEmployee(Employee emp)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            using (SqlCommand com = new SqlCommand("sp_update", con))
            {
                com.CommandType = CommandType.StoredProcedure;
                com.Parameters.AddWithValue("@eid", emp.eid);
                com.Parameters.AddWithValue("@ename", emp.ename);
                com.Parameters.AddWithValue("@esalary", emp.esalary);
                com.Parameters.AddWithValue("@edesig", emp.edesig);

                con.Open();
                com.ExecuteNonQuery();
            }
        }


        // ================== DELETE EMPLOYEE ==================
        public bool deleteEmployee(int id)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            using (SqlCommand com = new SqlCommand("sp_delete", con))
            {
                com.CommandType = CommandType.StoredProcedure;
                com.Parameters.AddWithValue("@eid", id);

                con.Open();
                int rows = com.ExecuteNonQuery();
                return rows > 0;
            }
        }

    }
}

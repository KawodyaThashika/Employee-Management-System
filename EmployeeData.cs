using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace EmployeeManagementSystem
{
    public class EmployeeData
    {
        public int id { get; set; }
        public string employee_id { get; set; }
        public string full_name { get; set; }
        public string gender { get; set; }
        public string contact_number { get; set; }
        public string position { get; set; }
        public int salary { get; set; }
        public string status { get; set; }




        public List<EmployeeData> employeeListData()
        {
            List<EmployeeData> list = new List<EmployeeData>();

            using (SqlConnection connect = new SqlConnection(@"Data Source=KAWODYA\SQLEXPRESS01;Initial Catalog=employee;Integrated Security=True"))
            {
                string query = "SELECT id,employee_id, full_name, gender, contact_number,position,salary,status  FROM employees WHERE delete_date IS NULL";

                using (SqlCommand cmd = new SqlCommand(query, connect))
                {
                    connect.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        EmployeeData emp = new EmployeeData
                        {
                            id = (int)reader["id"],
                            employee_id = reader["employee_id"].ToString(),
                            full_name = reader["full_name"].ToString(),
                            gender = reader["gender"].ToString(),
                            contact_number = reader["contact_number"].ToString(),
                            position = reader["position"].ToString(),
                            salary = (int)reader["salary"],
                            status = reader["status"].ToString()


                        };

                        list.Add(emp);
                    }

                    reader.Close();
                }
            }

            return list;
        }





        public List<EmployeeData> salaryemployeeListData()
        {
            List<EmployeeData> list = new List<EmployeeData>();

            using (SqlConnection connect = new SqlConnection(@"Data Source=KAWODYA\SQLEXPRESS01;Initial Catalog=employee;Integrated Security=True"))
            {
                string query = "SELECT id,employee_id, full_name, gender, contact_number,position,salary,status  FROM employees WHERE delete_date IS NULL";

                using (SqlCommand cmd = new SqlCommand(query, connect))
                {
                    connect.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        EmployeeData emp = new EmployeeData
                        {
                           
                            employee_id = reader["employee_id"].ToString(),
                            full_name = reader["full_name"].ToString(),
                            
                            
                            position = reader["position"].ToString(),
                            salary = (int)reader["salary"],
                            


                        };

                        list.Add(emp);
                    }

                    reader.Close();
                }
            }

            return list;
        }
    }
}

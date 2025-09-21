using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeManagementSystem
{
    internal class SalaryData
    {
        
        public string employee_id { get; set; }
        public string full_name { get; set; }
        
        public string position { get; set; }
        public int salary { get; set; }
       




        public List<SalaryData> salaryemployeeListData()
        {
            List<SalaryData> list = new List<SalaryData>();

            using (SqlConnection connect = new SqlConnection(@"Data Source=KAWODYA\SQLEXPRESS01;Initial Catalog=employee;Integrated Security=True"))
            {
                string query = "SELECT employee_id, full_name,position,salary FROM employees WHERE delete_date IS NULL";

                using (SqlCommand cmd = new SqlCommand(query, connect))
                {
                    connect.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        SalaryData sd = new SalaryData
                        {

                            employee_id = reader["employee_id"].ToString(),
                            full_name = reader["full_name"].ToString(),
                            
                            position = reader["position"].ToString(),
                            salary = (int)reader["salary"],



                        };

                        list.Add(sd);
                    }

                    reader.Close();
                }
            }

            return list;
        }
    }
}

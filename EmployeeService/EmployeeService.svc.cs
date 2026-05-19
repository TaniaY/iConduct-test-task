using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.ServiceModel.Web;

namespace EmployeeService
{
    public class EmployeeRestService : IEmployeeService
    {
        private static readonly string ConnectionString =
            ConfigurationManager.ConnectionStrings["EmployeeDb"].ConnectionString;

        public Employee GetEmployeeById(int id)
        {
            List<Employee> employees;

            using (var connection = new SqlConnection(ConnectionString))
            using (var command = connection.CreateCommand())
            {
                command.CommandText = "SELECT ID, Name, ManagerID, Enable FROM dbo.Employee";

                connection.Open();
                employees = ReadEmployees(command);
            }

            var root = employees.FirstOrDefault(employee => employee.ID == id);

            if (root == null)
            {
                throw new WebFaultException<string>("Employee not found.", HttpStatusCode.NotFound);
            }

            var employeesByManager = employees
                .Where(employee => employee.ManagerID.HasValue)
                .GroupBy(employee => employee.ManagerID.Value)
                .ToDictionary(group => group.Key, group => group.OrderBy(employee => employee.ID).ToList());

            FillEmployees(root, employeesByManager, new HashSet<int>());

            return root;
        }

        public bool EnableEmployee(int id, int enable)
        {
            if (enable != 0 && enable != 1)
            {
                throw new WebFaultException<string>("Enable must be 0 or 1.", HttpStatusCode.BadRequest);
            }

            using (var connection = new SqlConnection(ConnectionString))
            using (var command = connection.CreateCommand())
            {
                command.CommandText = "UPDATE dbo.Employee SET Enable = @enable WHERE ID = @id";
                command.Parameters.AddWithValue("@enable", enable);
                command.Parameters.AddWithValue("@id", id);

                connection.Open();
                return command.ExecuteNonQuery() > 0;
            }
        }

        private static List<Employee> ReadEmployees(SqlCommand command)
        {
            var employees = new List<Employee>();

            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    employees.Add(new Employee
                    {
                        ID = reader.GetInt32(0),
                        Name = reader.GetString(1),
                        ManagerID = reader.IsDBNull(2) ? (int?)null : reader.GetInt32(2),
                        Enable = Convert.ToInt32(reader.GetValue(3))
                    });
                }
            }

            return employees;
        }

        private static void FillEmployees(
            Employee employee,
            Dictionary<int, List<Employee>> employeesByManager,
            HashSet<int> path)
        {
            if (!path.Add(employee.ID))
            {
                return;
            }

            List<Employee> employees;

            if (!employeesByManager.TryGetValue(employee.ID, out employees))
            {
                return;
            }

            foreach (var childEmployee in employees)
            {
                if (path.Contains(childEmployee.ID))
                {
                    continue;
                }

                FillEmployees(childEmployee, employeesByManager, new HashSet<int>(path));
                employee.Employees.Add(childEmployee);
            }
        }
    }
}

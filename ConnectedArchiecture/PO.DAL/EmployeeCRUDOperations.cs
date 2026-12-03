using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using PO.MODELS;

namespace PO.DAL;

public class EmployeeCRUDOperations
{
    private readonly string _connectionString =
    @"Server=AMRUTHA96535W2\SQLEXPRESS;
      Database=AdoDotNetDB;
      Integrated Security=True;
      TrustServerCertificate=True;";
    public List<employees> GetAllEmployees()
    {
        List<employees> employees = new List<employees>();
        using (SqlConnection CN = new SqlConnection(_connectionString))
        {
            CN.Open();
            using (SqlCommand CMD = new SqlCommand())
            {
                CMD.Connection = CN;
                CMD.CommandType = CommandType.StoredProcedure;
                CMD.CommandText = "GetAllEmployees";
                SqlDataReader DR = CMD.ExecuteReader();
                while (DR.Read())
                {
                    employees emp = new employees()
                    {
                        EmpId = Convert.ToInt32(DR["EmpId"]),
                        EmpName = DR["EmpName"].ToString(),
                        Email = DR["Email"].ToString(),
                        Salary = Convert.ToDecimal(DR["Salary"])
                    };

                    employees.Add(emp);
                }
            }

        }
        return employees;
    }
          // 2. INSERT EMPLOYEE
        public int AddEmployee(employees emp)
    {
        using (SqlConnection CN =
               new SqlConnection(_connectionString))
        {
            CN.Open();

            using (SqlCommand CMD = new SqlCommand())
            {
                CMD.Connection = CN;
                CMD.CommandType = CommandType.StoredProcedure;
                CMD.CommandText = "InsertEmployee";

                CMD.Parameters.AddWithValue(
                    "@EmpName", emp.EmpName);

                CMD.Parameters.AddWithValue(
                    "@Email", emp.Email);

                CMD.Parameters.AddWithValue(
                    "@Salary", emp.Salary);

                int result = CMD.ExecuteNonQuery();

                return result;
            }
        }
    }

    // 3. GET EMPLOYEE BY ID
    public employees? GetEmployeeById(int empId)
    {
        using (SqlConnection CN =
               new SqlConnection(_connectionString))
        {
            CN.Open();

            using (SqlCommand CMD = new SqlCommand())
            {
                CMD.Connection = CN;
                CMD.CommandType = CommandType.StoredProcedure;
                CMD.CommandText = "GetEmployeeById";

                CMD.Parameters.AddWithValue("@EmpId", empId);

                using (SqlDataReader DR = CMD.ExecuteReader())
                {
                    if (DR.Read())
                    {
                        employees emp = new employees()
                        {
                            EmpId = Convert.ToInt32(DR["EmpId"]),
                            EmpName = DR["EmpName"].ToString(),
                            Email = DR["Email"].ToString(),
                            Salary = Convert.ToDecimal(DR["Salary"])
                        };

                        return emp;
                    }
                }
            }
        }

        return null;
    }

    // 4. UPDATE EMPLOYEE
    public int UpdateEmployee(employees emp)
    {
        using (SqlConnection CN =
               new SqlConnection(_connectionString))
        {
            CN.Open();

            using (SqlCommand CMD = new SqlCommand())
            {
                CMD.Connection = CN;
                CMD.CommandType = CommandType.StoredProcedure;
                CMD.CommandText = "UpdateEmployee";

                CMD.Parameters.AddWithValue(
                    "@EmpId", emp.EmpId);

                CMD.Parameters.AddWithValue(
                    "@EmpName", emp.EmpName);

                CMD.Parameters.AddWithValue(
                    "@Email", emp.Email);

                CMD.Parameters.AddWithValue(
                    "@Salary", emp.Salary);

                int result = CMD.ExecuteNonQuery();

                return result;
            }
        }
    }

    // 5. DELETE EMPLOYEE
    public int DeleteEmployee(int empId)
    {
        using (SqlConnection CN =
               new SqlConnection(_connectionString))
        {
            CN.Open();

            using (SqlCommand CMD = new SqlCommand())
            {
                CMD.Connection = CN;
                CMD.CommandType = CommandType.StoredProcedure;
                CMD.CommandText = "DeleteEmployee";

                CMD.Parameters.AddWithValue(
                    "@EmpId", empId);

                int result = CMD.ExecuteNonQuery();

                return result;
            }
        }
    }
}

            
    



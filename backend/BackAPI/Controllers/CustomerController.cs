using BackAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace BackAPI.Controllers
{
    [Route("api/[controller]/[Action]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        public CustomerController()
        {

        }

        [HttpGet]
        public ActionResult GetCustomerData()
        {
            var connectionString = string.Empty;
            SqlConnection conn = new SqlConnection
            {
                ConnectionString = "Data Source=LAPTOP-TP32FQPF\\SQLEXPRESS;Database=Inventory;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False"
            };


            SqlCommand cmd = new SqlCommand
            {
                CommandText = "sp_GetCustomer",
                CommandType = System.Data.CommandType.StoredProcedure,
                Connection = conn
            };

            conn.Open();

            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                var customerList = new List<CustomerModel>();
                while (reader.Read())
                {
                    var inventoryItem = new CustomerModel
                    {
                        CustomerID = Convert.ToInt32(reader["CustomerID"]),
                        CustomerName = reader["CustomerName"].ToString() ?? "",
                        CustomerEmail = reader["CustomerEmail"].ToString() ?? "",
                        CustomerPhone = reader["CustomerPhone"].ToString() ?? "",
                        RegistrationDate = Convert.ToDateTime(reader["RegistrationDate"])
                    };
                    customerList.Add(inventoryItem);
                }
                conn.Close();
                return Ok(customerList);
            }
        }

        [HttpPost]
        public ActionResult SaveCustomerData(CustomerModel model)
        {
            var connectionString = string.Empty;
            SqlConnection conn = new SqlConnection
            {
                ConnectionString = "Data Source=LAPTOP-TP32FQPF\\SQLEXPRESS;Database=Inventory;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False"
            };

            SqlCommand cmd = new SqlCommand
            {
                CommandText = "sp_AddCustomer",
                CommandType = System.Data.CommandType.StoredProcedure,
                Connection = conn
            };

            cmd.Parameters.AddWithValue("@CustomerName", model.CustomerName);
            cmd.Parameters.AddWithValue("@CustomerPhone", model.CustomerPhone);
            cmd.Parameters.AddWithValue("@CustomerEmail", model.CustomerEmail);
            cmd.Parameters.AddWithValue("@RegistrationDate", model.RegistrationDate);

            conn.Open();

            cmd.ExecuteNonQuery();

            conn.Close();

            return Ok(new { message = "Customer Added Successfully" });
        }


        [HttpPut]
        public ActionResult UpdateCustomerData(CustomerModel model)
        {
            var connectionString = string.Empty;
            SqlConnection conn = new SqlConnection
            {
                ConnectionString = "Data Source=LAPTOP-TP32FQPF\\SQLEXPRESS;Database=Inventory;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False"
            };

            SqlCommand cmd = new SqlCommand
            {
                CommandText = "sp_UpdateCustomer",
                CommandType = System.Data.CommandType.StoredProcedure,
                Connection = conn
            };

            cmd.Parameters.AddWithValue("@CustomerID", model.CustomerID);
            cmd.Parameters.AddWithValue("@CustomerName", model.CustomerName);
            cmd.Parameters.AddWithValue("@CustomerPhone", model.CustomerPhone);
            cmd.Parameters.AddWithValue("@CustomerEmail", model.CustomerEmail);
            cmd.Parameters.AddWithValue("@RegistrationDate", model.RegistrationDate);

            conn.Open();

            cmd.ExecuteNonQuery();

            conn.Close();

            return Ok(new { message = "Customer Added Successfully" });
        }

        [HttpDelete]
        public ActionResult DeleteCustomerData(int CustomerID)
        {
            var connectionString = string.Empty;
            SqlConnection conn = new SqlConnection
            {
                ConnectionString = "Data Source=LAPTOP-TP32FQPF\\SQLEXPRESS;Database=Inventory;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False"
            };

            SqlCommand cmd = new SqlCommand
            {
                CommandText = "sp_DeleteCustomer",
                CommandType = System.Data.CommandType.StoredProcedure,
                Connection = conn
            };

            cmd.Parameters.AddWithValue("@CustomerID", CustomerID);

            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();

            return Ok(new { message = "Inventory Deleted Successfully" });
        }
    }
}

using BackAPI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;


namespace BackAPI.Controllers
{
    [Route("api/[controller]/[Action]")]
    [ApiController]
    public class InventoryController : ControllerBase
    {
        public InventoryController() 
        {

        }

        [HttpGet]
        public ActionResult GetInventoryData()
        {
            var connectionString = string.Empty;
            SqlConnection conn = new SqlConnection
            {
                ConnectionString = "Data Source=LAPTOP-TP32FQPF\\SQLEXPRESS;Database=Inventory;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False"
            };


            SqlCommand cmd = new SqlCommand
            {
                CommandText = "sp_GetInventoryData",
                CommandType = System.Data.CommandType.StoredProcedure,
                Connection = conn
            };

            conn.Open();

            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                var inventoryList = new List<InventoryModel>();
                while (reader.Read())
                {
                    var inventoryItem = new InventoryModel
                    {
                        ID = Convert.ToInt32(reader["ID"]),
                        ProductID = reader["ProductID"].ToString() ?? "",
                        ProductName = reader["ProductName"].ToString() ?? "",
                        StockQuantity = Convert.ToInt32(reader["StockQuantity"]),
                        ReorderStock = Convert.ToInt32(reader["ReorderStock"])
                    };
                    inventoryList.Add(inventoryItem);
                }
                conn.Close();
                return Ok(inventoryList);
            }
        }

        [HttpPost]
        public ActionResult SaveInventoryData(InventoryModel model)
        {
            var connectionString = string.Empty;
            SqlConnection conn = new SqlConnection
            {
                ConnectionString = "Data Source=LAPTOP-TP32FQPF\\SQLEXPRESS;Database=Inventory;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False"
            };


            SqlCommand cmd = new SqlCommand
            {
                CommandText = "sp_SaveInventoryData",
                CommandType = System.Data.CommandType.StoredProcedure,
                Connection = conn
            };

            cmd.Parameters.AddWithValue("@ProductID", model.ProductID);
            cmd.Parameters.AddWithValue("@ProductName", model.ProductName);
            cmd.Parameters.AddWithValue("@StockQuantity", model.StockQuantity);
            cmd.Parameters.AddWithValue("@ReorderStock", model.ReorderStock);

            conn.Open();

            cmd.ExecuteNonQuery();

            conn.Close();

            return Ok(new { message = "Inventory Saved Successfully" });
        }

        [HttpDelete]
        public ActionResult DeleteInventoryData(string ProductID)
        {
            var connectionString = string.Empty;
            SqlConnection conn = new SqlConnection
            {
                ConnectionString = "Data Source=LAPTOP-TP32FQPF\\SQLEXPRESS;Database=Inventory;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False"
            };


            SqlCommand cmd = new SqlCommand
            {
                CommandText = "sp_DeleteInventoryData",
                CommandType = System.Data.CommandType.StoredProcedure,
                Connection = conn
            };

            cmd.Parameters.AddWithValue("@ProductID", ProductID);

            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();

            return Ok(new { message = "Inventory Deleted Successfully" });
        }
    }
}

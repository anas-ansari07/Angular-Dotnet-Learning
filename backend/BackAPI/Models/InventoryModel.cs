namespace BackAPI.Models
{
    public class InventoryModel
    {
        public int ID { get; set; }

        #region Properties

            public string ProductID { get; set; } = string.Empty;
            public string ProductName { get; set; } = string.Empty;
            public int StockQuantity { get; set; }
            public int ReorderStock { get; set; }

        #endregion
    }
}

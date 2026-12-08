using System.Data;
using System.Data.SqlClient;

namespace FoodMenuApp
{
    public class FoodItem
    {
        public int ItemID { get; set; }
        public string ItemName { get; set; }
        public string Category { get; set; }
        public decimal Price { get; set; }
        public bool IsAvailable { get; set; }

        // يضيف صنف الطعام الحالي إلى قاعدة البيانات.
        public void AddItem()
        {
            using (SqlConnection conn = database_connection.GetConnection())
            {
                conn.Open();
                using (SqlCommand command = new SqlCommand("INSERT INTO FoodItems (ItemName, Category, Price, IsAvailable) VALUES (@ItemName, @Category, @Price, @IsAvailable)", conn))
                {
                    command.Parameters.AddWithValue("@ItemName", ItemName);
                    command.Parameters.AddWithValue("@Category", Category);
                    command.Parameters.AddWithValue("@Price", Price);
                    command.Parameters.AddWithValue("@IsAvailable", IsAvailable);
                    command.ExecuteNonQuery();
                }
            }
        }

        // يعدل بيانات صنف الطعام المحدد في قاعدة البيانات.
        public void UpdateItem()
        {
            using (SqlConnection conn = database_connection.GetConnection())
            {
                conn.Open();
                using (SqlCommand command = new SqlCommand("UPDATE FoodItems SET ItemName = @ItemName, Category = @Category, Price = @Price, IsAvailable = @IsAvailable WHERE ItemID = @ItemID", conn))
                {
                    command.Parameters.AddWithValue("@ItemID", ItemID);
                    command.Parameters.AddWithValue("@ItemName", ItemName);
                    command.Parameters.AddWithValue("@Category", Category);
                    command.Parameters.AddWithValue("@Price", Price);
                    command.Parameters.AddWithValue("@IsAvailable", IsAvailable);
                    command.ExecuteNonQuery();
                }
            }
        }

        // يحذف صنف الطعام المحدد من قاعدة البيانات.
        public void DeleteItem()
        {
            using (SqlConnection conn = database_connection.GetConnection())
            {
                conn.Open();
                using (SqlCommand command = new SqlCommand("DELETE FROM FoodItems WHERE ItemID = @ItemID", conn))
                {
                    command.Parameters.AddWithValue("@ItemID", ItemID);
                    command.ExecuteNonQuery();
                }
            }
        }

        // يجلب جميع أصناف الطعام ويعيدها كجدول بيانات.
        public DataTable GetAll()
        {
            using (SqlConnection conn = database_connection.GetConnection())
            {
                using (SqlDataAdapter adapter = new SqlDataAdapter("SELECT ItemID, ItemName, Category, Price, IsAvailable FROM FoodItems ORDER BY ItemID", conn))
                {
                    DataTable table = new DataTable();
                    adapter.Fill(table);
                    return table;
                }
            }
        }
    }
}

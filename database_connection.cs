using System.Data.SqlClient;

namespace FoodMenuApp
{
    public static class database_connection
    {
        // ينشئ اتصال قاعدة البيانات ويعيده إلى الجزء الذي يحتاجه.
        public static SqlConnection GetConnection()
        {
            return new SqlConnection("Data Source=.;Initial Catalog=Restaurant_DB;Integrated Security=True");
        }
    }
}

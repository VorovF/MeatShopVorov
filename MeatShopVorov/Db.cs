using System.Data.SqlClient;
using MySql.Data.MySqlClient;

namespace MeatShopVorov
{
    public static class Db
    {
        public static MySqlConnection GetConnection()
        {
            var conn = new MySqlConnection(BaseConfig.ConnectionString);
            conn.Open();
            return conn;
        }
    }
}
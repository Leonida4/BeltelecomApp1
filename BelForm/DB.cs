using System.Configuration;
using Microsoft.Data.SqlClient;

namespace BeltelecomApp
{
    public static class DB
    {
        public static SqlConnection Get()
        {
                return new SqlConnection(
                ConfigurationManager.ConnectionStrings["db"].ConnectionString);
        }
    }
}

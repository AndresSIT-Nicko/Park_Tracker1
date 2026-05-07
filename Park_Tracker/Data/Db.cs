using MySql.Data.MySqlClient;

namespace Park_Tracker.Data
{
    public class Db
    {
        private readonly IConfiguration _configuration;

        public Db(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public MySqlConnection GetConnection()
        {
            return new MySqlConnection(
                _configuration.GetConnectionString("DefaultConnection")
            );
        }
    }
}

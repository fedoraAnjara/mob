using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatServer.Database
{
    public static class DbConn
    {
        private static string connectionString = "Host=localhost;Port=5432;Database=MobileChat;Username=postgres;Password=240503";

        public static NpgsqlConnection GetConnection()
        {
            return new NpgsqlConnection(connectionString);
        }
    }
}

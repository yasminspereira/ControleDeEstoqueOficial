using Npgsql;
using System;

namespace ControleEstoque.Data
{
    public static class DatabaseConnection
    {
        private static string connectionString = "Host=localhost;Database=controle_estoque;Username=postgres;Password=bancodedados";

        public static NpgsqlConnection GetConnection()
        {
            return new NpgsqlConnection(connectionString);
        }
    }
}
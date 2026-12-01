using System;
using System.Collections.Generic;
using System.Text;
using MySql.Data.MySqlClient;

namespace BoardGameDesktop
{
    internal class Database
    {
        private const string connectionString = "server=localhost;database=boardgamedb;uid=root;pwd=;";

        public static List<BoardGame> GetAllBoardGames()
        {
            List<BoardGame> boardGames = new List<BoardGame>();
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT * FROM boardgames";
                MySqlCommand command = new MySqlCommand(query, connection);
                MySqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    int id = reader.GetInt32("id");
                    string name = reader.GetString("name");
                    string category = reader.GetString("category");
                    int players = reader.GetInt32("players");
                    BoardGame boardGame = new BoardGame(id, name, category, players);
                    boardGames.Add(boardGame);
                }
            }
            return boardGames;
        }

        public static void AddBoardGame(string name, string category, int players)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                string query = "INSERT INTO boardgames (name, category, players) VALUES (@name, @category, @players)";
                MySqlCommand command = new MySqlCommand(query, connection);
                command.Parameters.AddWithValue("@name", name);
                command.Parameters.AddWithValue("@category", category);
                command.Parameters.AddWithValue("@players", players);
                command.ExecuteNonQuery();
            }
        }

        public static List<string> GetCategories()
        {
            List<string> categories = new List<string>();
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT DISTINCT category FROM boardgames";
                MySqlCommand command = new MySqlCommand(query, connection);
                MySqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    string category = reader.GetString("category");
                    categories.Add(category);
                }
            }
            return categories;
        }
    }           
}

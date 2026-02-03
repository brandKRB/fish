






using Microsoft.Data.Sqlite;

namespace fishing.Pages;

public class DataBase
{
    public bool WriteData(string email, string password)
    {
        SqliteConnection connection = new SqliteConnection("Data Source=M:\\programming\\fishing\\DataBase\\auth.sqlite");
        try
        {
            connection.Open();

            using (SqliteCommand command = new SqliteCommand())
            {
                command.Connection = connection;
                command.CommandText = @"CREATE TABLE IF NOT EXISTS Users (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Email TEXT UNIQUE NOT NULL,
                Password TEXT NOT NULL,
                CreatedAt TEXT DEFAULT (datetime('now'))
            );";
                command.ExecuteNonQuery();

                command.CommandText = @"INSERT INTO Users (Email, Password, CreatedAt)
            SELECT @Email, @Password, datetime('now')
            WHERE NOT EXISTS (
                SELECT 1 FROM Users WHERE Email = @Email
            );";
                command.Parameters.AddWithValue("@Email", email);
                command.Parameters.AddWithValue("@Password", password);

                command.ExecuteNonQuery();

                return true;
            }
        }
        catch(SqliteException ex)
        {
            Console.WriteLine($"Ошибка : {ex}");
            return false;
        }
    }
}
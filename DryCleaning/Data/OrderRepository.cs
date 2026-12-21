
using DryCleaning.Models;
using Microsoft.Data.Sqlite;

namespace DryCleaning.Data;

public class OrderRepository
{
    private readonly string connectionString;

    public OrderRepository(string databasePath)
    {
        connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = databasePath
        }.ToString();
    }

    private SqliteConnection CreateConnection()
    {
        return new SqliteConnection(connectionString);
    }

    public void InitializeDatabase()
    {
        using var connection = CreateConnection();
        connection.Open();

        string sql = """
            CREATE TABLE IF NOT EXISTS Orders (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                OwnerName TEXT NOT NULL,
                ItemDescription TEXT NOT NULL,
                ServiceType TEXT NOT NULL,
                AcceptanceDate TEXT NOT NULL,
                Cost REAL NOT NULL
            );
            """;

        using var command = new SqliteCommand(sql, connection);
        command.ExecuteNonQuery();
    }

    public void Add(Order order)
    {
        using var connection = CreateConnection();
        connection.Open();

        string sql = """
            INSERT INTO Orders
            (
                OwnerName,
                ItemDescription,
                ServiceType,
                AcceptanceDate,
                Cost
            )
            VALUES
            (
                @OwnerName,
                @ItemDescription,
                @ServiceType,
                @AcceptanceDate,
                @Cost
            );
            """;

        using var command = new SqliteCommand(sql, connection);

        command.Parameters.AddWithValue(
            "@OwnerName", order.OwnerName);

        command.Parameters.AddWithValue(
            "@ItemDescription", order.ItemDescription);

        command.Parameters.AddWithValue(
            "@ServiceType", order.ServiceType);

        command.Parameters.AddWithValue(
            "@AcceptanceDate",
            order.AcceptanceDate.ToString("yyyy-MM-dd"));

        command.Parameters.AddWithValue(
            "@Cost", (double)order.Cost);

        command.ExecuteNonQuery();
    }

    public List<Order> GetAll()
    {
        var orders = new List<Order>();

        using var connection = CreateConnection();
        connection.Open();

        string sql = """
            SELECT
                Id,
                OwnerName,
                ItemDescription,
                ServiceType,
                AcceptanceDate,
                Cost
            FROM Orders
            ORDER BY Id DESC;
            """;

        using var command = new SqliteCommand(sql, connection);
        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            orders.Add(new Order
            {
                Id = reader.GetInt32(0),
                OwnerName = reader.GetString(1),
                ItemDescription = reader.GetString(2),
                ServiceType = reader.GetString(3),
                AcceptanceDate = DateTime.Parse(
                    reader.GetString(4)),
                Cost = Convert.ToDecimal(reader.GetDouble(5))
            });
        }

        return orders;
    }
}

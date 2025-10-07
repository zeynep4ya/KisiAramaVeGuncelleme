using MySql.Data.MySqlClient;

public class DB
{
    private MySqlConnection connection = new MySqlConnection("Server=localhost;Database=nyp_odev;Uid=root;Pwd=;");

    public MySqlConnection Connect()
    {
        if (connection.State == System.Data.ConnectionState.Closed)
            connection.Open();
        return connection;
    }

    public void Disconnect()
    {
        if (connection.State == System.Data.ConnectionState.Open)
            connection.Close();
    }
}


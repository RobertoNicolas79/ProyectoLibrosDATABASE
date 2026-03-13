using Microsoft.Data.Sqlite;

//El DATASOURCE debe ser el nombre exacto del archivo DB
var connectionString = "Data Source = /home/robertonicolas/Tablas/Archivos DB/LibrosAutoresDB";

using (var connection = new SqliteConnection(connectionString))
{
    connection.Open();

    var command = connection.CreateCommand();


    //Aqui se escribe el SQL
    command.CommandText = "select Name, UserRating from LibrosConAutores where UserRating >= 4.8";

    using (var reader = command.ExecuteReader())
    {
        Console.WriteLine("----Resultados de Base de datos----");

        while (reader.Read())
        {
            var libro = reader.GetString(0);
            var rating = reader.GetString(1);

            Console.WriteLine($"Rating: {rating}, Libro: {libro}");
        }
    }
}
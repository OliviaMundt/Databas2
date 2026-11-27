using Npgsql;
using ReceptApp.Models;

public class DietRepository{

    public async void AddDiet(){

        var connectionString = "Host=localhost;Port=5432;Database=postgres;Username=postgres;Password=Gloria123";
        await using var dataSource = NpgsqlDataSource.Create(connectionString);

        await using (var cmd = dataSource.CreateCommand("INSERT INTO data Diet VALUES ($1)"))
        {
            cmd.Parameters.AddWithValue("Hello world");
            await cmd.ExecuteNonQueryAsync();
            
        }
    }

    public List<Diet> GetAllDiets(){
        var connectionString = "Host=localhost;Port=5432;Database=postgres;Username=postgres;Password=Gloria123";
        using var dataSource = NpgsqlDataSource.Create(connectionString);
        List<Diet> AllDiets = new List<Diet>();


        using (var cmd = dataSource.CreateCommand("SELECT id, name FROM diet"))
        using (var reader = cmd.ExecuteReader())
        {

            while (reader.Read())
            {
                Diet diet = new Diet
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1)
                };
                AllDiets.Add(diet);
            }
        }
        return AllDiets;
    }

    //update diet(int id, diet diet)
    //id för diet
    // delete
}
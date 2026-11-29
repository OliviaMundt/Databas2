namespace Labb2.DAL;

using Npgsql;
using Labb2.Models;



public class DietRepository{

    public void AddDiet(Diet diet)
    {
        var connectionString = "Host=localhost;Port=5432;Database=receptdb;Username=postgres;Password=Gloria123";
        using var dataSource = NpgsqlDataSource.Create(connectionString);
        using (var cmd = dataSource.CreateCommand("INSERT INTO diet (name) VALUES ($1)"))
        {
            cmd.Parameters.AddWithValue(diet.Name);
            cmd.ExecuteNonQuery();
        }
    }

    public List<Diet> GetAllDiets(){
        var connectionString = "Host=localhost;Port=5432;Database=receptdb;Username=postgres;Password=Gloria123";
        using var dataSource = NpgsqlDataSource.Create(connectionString);
        List<Diet> AllDiets = new List<Diet>();


        using (var cmd = dataSource.CreateCommand("SELECT id, namne FROM diet"))
        using (var reader = cmd.ExecuteReader())
        {

            while (reader.Read())
            {
                Diet diet = new Diet
                {
                    DietId = reader.GetInt32(0),
                    Name = reader.GetString(1)
                };
                AllDiets.Add(diet);
            }
        }
        return AllDiets;
    }

    public void UpdateDiet(Diet diet)
    {
        var connectionString = "Host=localhost;Port=5432;Database=receptdb;Username=postgres;Password=Gloria123";
        using var dataSource = NpgsqlDataSource.Create(connectionString);

        using (var cmd = dataSource.CreateCommand("UPDATE diet SET name = $1 WHERE id = $2"))
        {
            cmd.Parameters.AddWithValue(diet.Name);
            cmd.Parameters.AddWithValue(diet.DietId);
            cmd.ExecuteNonQuery();

        }

    }

    public void DeleteDiet(Diet diet)
    {
        var connectionString = "Host=localhost;Port=5432;Database=receptdb;Username=postgres;Password=Gloria123";
        using var dataSource = NpgsqlDataSource.Create(connectionString);

        using (var cmd = dataSource.CreateCommand("DELETE FROM diet WHERE id = $1"))
        {
            cmd.Parameters.AddWithValue(diet.DietId);
            cmd.ExecuteNonQuery();

        }
        
    }

    public Diet? GetDietById(int id)
    {
        var connectionString = "Host=localhost;Port=5432;Database=receptdb;Username=postgres;Password=Gloria123";
        using var dataSource = NpgsqlDataSource.Create(connectionString);

        using (var cmd = dataSource.CreateCommand("SELECT id, name FROM diet WHERE diet_id = $1"))
        {
            cmd.Parameters.AddWithValue(id);

            using (var reader = cmd.ExecuteReader())
            {
                if (reader.Read())
                {
                    Diet diet = new Diet();

                    diet.DietId = Convert.ToInt32(reader["diet_id"]);
                    diet.Name = reader["diet_innehaller"].ToString()!;

                    return diet;
                }
            }

        }
        return null;
        
    }

}
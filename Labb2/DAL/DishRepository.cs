namespace Labb2.DAL;

using Npgsql;
using Labb2.Models;



public class DishRepository{

    public void AddDish(Dish dish)
    {
        var connectionString = "Host=localhost;Port=5432;Database=receptdb;Username=postgres;Password=Gloria123";
        using var dataSource = NpgsqlDataSource.Create(connectionString);

        int newDishId;
        using (var cmd = dataSource.CreateCommand("INSERT INTO dish (name, cooking_time) VALUES ($1, $2) RETURNING id"))
        {
            cmd.Parameters.AddWithValue(dish.Name);
            cmd.Parameters.AddWithValue(dish.Time);

            newDishId = Convert.ToInt32(cmd.ExecuteScalar());
        }

            if (dish.Diets != null)
            {
                foreach (Diet diet in dish.Diets)
                {
                    using (var cmd = dataSource.CreateCommand("INSERT INTO dish_diet (dish_id, diet_id) VALUES ($1, $2)"))
                    {
                        cmd.Parameters.AddWithValue(newDishId);
                        cmd.Parameters.AddWithValue(diet.DietId);
                        cmd.ExecuteNonQuery();
                    }

                }
            }
    }
    

    public List<Dish> GetAllDishes()
    {
        var connectionString = "Host=localhost;Port=5432;Database=receptdb;Username=postgres;Password=Gloria123";
        using var dataSource = NpgsqlDataSource.Create(connectionString);
        List<Dish> AllDishes = new List<Dish>();

        using (var cmd = dataSource.CreateCommand("SELECT id, name, cooking_time FROM dish"))
        using (var reader = cmd.ExecuteReader())
        {

            while (reader.Read())
            {
                Dish dish = new Dish
                {
                    DishId = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Time = reader.GetInt32(2),
                };
                AllDishes.Add(dish);
            }
        }

            foreach (Dish dish in AllDishes)
            {
              dish.Diets = GetAllDietsByDish(dish.DishId);

            }
        return AllDishes;
            

    }


///
    public void UpdateDish(Dish dish)
    {
        var connectionString = "Host=localhost;Port=5432;Database=receptdb;Username=postgres;Password=Gloria123";
        using var dataSource = NpgsqlDataSource.Create(connectionString);

        using (var cmd = dataSource.CreateCommand("UPDATE dish SET mat_matratt = $1 WHERE mat_id = $2"))
        {
            cmd.Parameters.AddWithValue(dish.Name);
            cmd.Parameters.AddWithValue(dish.DishId);
            cmd.ExecuteNonQuery();

        }

    }

    public void DeleteDish(Dish dish)
    {
        var connectionString = "Host=localhost;Port=5432;Database=receptdb;Username=postgres;Password=Gloria123";
        using var dataSource = NpgsqlDataSource.Create(connectionString);

        using (var cmd = dataSource.CreateCommand("DELETE FROM dish WHERE mat_id = $1"))
        {
            cmd.Parameters.AddWithValue(dish.DishId);
            cmd.ExecuteNonQuery();

        }
        
    }

    public Dish? GetAllDietsByDish(int id)
    {
        var connectionString = "Host=localhost;Port=5432;Database=receptdb;Username=postgres;Password=Gloria123";
        using var dataSource = NpgsqlDataSource.Create(connectionString);

        using (var cmd = dataSource.CreateCommand("SELECT diet_id, diet_innehaller FROM diet WHERE diet_id = $1"))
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
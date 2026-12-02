namespace Labb2.DAL;

using Npgsql;
using Labb2.Models;



public class DishRepository
{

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


    public List<Dish> SearchDishes(string searchString)
    {
        var connectionString = "Host=localhost;Port=5432;Database=receptdb;Username=postgres;Password=Gloria123";
        using var dataSource = NpgsqlDataSource.Create(connectionString);
        List<Dish> AllDishes = new List<Dish>();

        using (var cmd = dataSource.CreateCommand("SELECT id, name, cooking_time FROM dish WHERE name ILIKE $1"))
        {
            cmd.Parameters.AddWithValue($"%{searchString}%");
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
    }



    public List<Diet> GetAllDietsByDish(int dishId)
    {
        var connectionString = "Host=localhost;Port=5432;Database=receptdb;Username=postgres;Password=Gloria123";
        using var dataSource = NpgsqlDataSource.Create(connectionString);
        List<Diet> diets = new List<Diet>();


        String sql = @"SELECT diet.id, diet.name 
                    FROM diet 
                    JOIN dish_diet ON diet.id = dish_diet.diet_id 
                    WHERE dish_diet.dish_id = $1";
        using (var cmd = dataSource.CreateCommand(sql))
        {
            cmd.Parameters.AddWithValue(dishId);

            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    Diet diet = new Diet
                    {
                        DietId = reader.GetInt32(0),
                        Name = reader.GetString(1)
                    };
                    diets.Add(diet);
                }
            }

        }
        return diets;

    }

    public void UpdateDish(Dish dish)
    {
        var connectionString = "Host=localhost;Port=5432;Database=receptdb;Username=postgres;Password=Gloria123";
        using var dataSource = NpgsqlDataSource.Create(connectionString);

        using (var cmd = dataSource.CreateCommand("UPDATE dish SET name = $1, cooking_time = $2 WHERE id = $3"))
        {
            cmd.Parameters.AddWithValue(dish.Name);
            cmd.Parameters.AddWithValue(dish.Time);
            cmd.Parameters.AddWithValue(dish.DishId);
            cmd.ExecuteNonQuery();

        }

        using (var deleteCmd = dataSource.CreateCommand("DELETE FROM dish_diet WHERE dish_id = $1"))
        {
            deleteCmd.Parameters.AddWithValue(dish.DishId);
            deleteCmd.ExecuteNonQuery();
        }

        if (dish.Diets != null)
        {
            foreach (Diet diet in dish.Diets)
            {
                using (var cmd = dataSource.CreateCommand("SELECT COUNT(*) FROM dish_diet WHERE dish_id = $1 AND diet_id = $2"))
                {

                    cmd.Parameters.AddWithValue(dish.DishId);
                    cmd.Parameters.AddWithValue(diet.DietId);
                    if (Convert.ToInt32(cmd.ExecuteScalar()) == 0)
                    {
                        using (var cmd1 = dataSource.CreateCommand("INSERT INTO dish_diet (dish_id, diet_id) VALUES ($1, $2)"))
                        {
                            cmd1.Parameters.AddWithValue(dish.DishId);
                            cmd1.Parameters.AddWithValue(diet.DietId);
                            cmd1.ExecuteNonQuery();

                        }
                    }
                }

            }
        }

    }


    public void DeleteDish(Dish dish)
    {
        var connectionString = "Host=localhost;Port=5432;Database=receptdb;Username=postgres;Password=Gloria123";
        using var dataSource = NpgsqlDataSource.Create(connectionString);

        using (var cmd = dataSource.CreateCommand("DELETE FROM dish WHERE id = $1"))
        {
            cmd.Parameters.AddWithValue(dish.DishId);
            cmd.ExecuteNonQuery();

        }

    }


    public List<Dish> SortDishByTime()
    {
        var connectionString = "Host=localhost;Port=5432;Database=receptdb;Username=postgres;Password=Gloria123";
        using var dataSource = NpgsqlDataSource.Create(connectionString);
        List<Dish> AllDishes = new List<Dish>();

        using (var cmd = dataSource.CreateCommand("SELECT * FROM dish ORDER BY cooking_time"))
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


    public Dish? GetDishById(int id)
    {
        var connectionString = "Host=localhost;Port=5432;Database=receptdb;Username=postgres;Password=Gloria123";
        using var dataSource = NpgsqlDataSource.Create(connectionString);

        using (var cmd = dataSource.CreateCommand("SELECT id, name, cooking_time FROM dish WHERE id = $1"))
        {
            cmd.Parameters.AddWithValue(id);
            using (var reader = cmd.ExecuteReader())
            {
                if (reader.Read())
                {
                    Dish dish = new Dish
                    {
                        DishId = reader.GetInt32(0),
                        Name = reader.GetString(1),  
                        Time = reader.GetInt32(2),
                        Diets = GetAllDietsByDish(id)                  
                    };
                    return dish;
                }
            }
        }
        return null; 

    }

    public List<Dish> FilterDishesByDiet(int dietId)
    {
        List<Dish> allDishes = GetAllDishes();
        List<Dish> filteredDishes = new List<Dish>();

        foreach (Dish dish in allDishes)
        {
            if (dish.Diets != null && dish.Diets.Any(d => d.DietId == dietId))
            {
                filteredDishes.Add(dish);
            }
        }

        return filteredDishes;
    }

}

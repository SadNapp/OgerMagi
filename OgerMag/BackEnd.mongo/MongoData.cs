using System;
using MongoDB.Driver;
using System.Threading.Tasks;
using OgerMag.Models;

namespace BackEnd.mongo;

/// <summary>
/// MongoDB data operations for hero data.
/// Will be replaced with PostgreSQL implementation in the future.
/// </summary>
public class Mongo
{
    public static async Task DataBase()
    {
        try
        {
            string connectionString = "mongodb://localhost:27017";
            var client = new MongoClient(connectionString);
            var database = client.GetDatabase("Casino");
            var collection = database.GetCollection<Hero>("CasinoHeros");

            var heroData = new HeroData();
            var heros = heroData.GetHeroes();

            // Clear existing data before inserting
            await collection.DeleteManyAsync(_ => true);
            
            // Insert hero data
            await collection.InsertManyAsync(heros);
            Console.WriteLine("All heroes were successfully added to MongoDB!");
        }
        catch (MongoException ex)
        {
            Console.WriteLine($"MongoDB Error: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}

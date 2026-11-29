using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Npgsql;

namespace Discount.Infrastructure.Extensions
{
    public static class DbExtension
    {
        public static IHost MigrateDatabase<TContext>(this IHost host)
        {
            using var scope = host.Services.CreateScope();
            var serviceProvider = scope.ServiceProvider;
            var logger = serviceProvider.GetRequiredService<ILogger<TContext>>();
            var configuration = serviceProvider.GetRequiredService<IConfiguration>();
            try
            {
                logger.LogInformation("Start Migration on DbContextName",typeof(TContext).Name);
                //Migrate
                ApplyMigrateOnDB<TContext>(configuration);
                logger.LogInformation("Database was migrated");
            }
            catch (Exception e)
            {
                logger.LogError(e,"An Error Occured in the Database {DbContextName}",typeof(TContext).Name);
                throw;
            }
            return host;
        }

        private static void ApplyMigrateOnDB<TContext>(IConfiguration configuration)
        {
            var retry = 5;
            while (retry>0)
            {
                try
                {
                    using var connection =
                        new NpgsqlConnection(configuration.GetValue<string>("DatabaseSettings:ConnectionString"));
                    connection.Open();
                    using var cmd = new NpgsqlCommand();
                    cmd.Connection = connection;
                    //Drop Table
                    cmd.CommandText = "DROP TABLE IF EXIST COUPON";
                    cmd.ExecuteNonQuery();
                    //Create Table
                    cmd.CommandText = @"CREATE TABLE Coupon(Id SERIAL PRIMARY KEY,
                                      ProductId TEXT,
                                      ProductName VARCHAR(500) NOT NULL,
                                      Description TEXT,
                                      Amount INT)";   


                    cmd.ExecuteNonQuery();
                    //Seed Data 1
                    cmd.CommandText = "INSERT INTO Coupon(ProductName,Description,Amount,ProductId) VALUES('Essence Mascara Lash Princess','The Essence Mascara Lash Princess is a popular mascara known for its volumizing and lengthening effects. Achieve dramatic lashes with this long-lasting and cruelty-free formula.',500,'66b6a1010000000000000001')";
                    cmd.ExecuteNonQuery();  
                    //Seed Data 2
                    cmd.CommandText = "INSERT INTO Coupon(ProductName,Description,Amount,ProductId) VALUES('Eyeshadow Palette with Mirror','The Eyeshadow Palette with Mirror offers a versatile range of eyeshadow shades for creating stunning eye looks. With a built-in mirror, it's convenient for on-the-go makeup application.',700,'66b6a1010000000000000002')";
                    cmd.ExecuteNonQuery();
                    break;
                }
                catch (Exception e)
                {
                    retry--;
                    if (retry==0)
                    {
                        throw;
                    }
                    Thread.Sleep(2000);
                    ;
                }
            }
        }
    }
}

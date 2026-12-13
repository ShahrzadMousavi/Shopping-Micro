using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Ordering.Infrastructure.Data
{
    public class OrderContextFactory:IDesignTimeDbContextFactory<OrderContext>
    {
        //Migrations
        public OrderContext CreateDbContext(string[] args)
        {
            var optionsBuilder=new DbContextOptionsBuilder<OrderContext>();
            optionsBuilder.UseSqlServer("Database=OrderDb;");
            //Seed Data EF Core 9
            //optionsBuilder.UseAsyncSeeding(async (context, _, token) =>
            //{
            //    await OrderSeedData.SeedAsync(context);
            //});
            return new OrderContext(optionsBuilder.Options); 
        }
    }
}

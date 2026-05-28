// public class Order
// {
//     public int Id { get; set; }
//     public int CustomerId { get; set; }
//     public int ProductId { get; set; }
// }

// services.AddDbContext<AppDbContext>(options =>
//     options.UseNpgsql("Host=localhost;Database=test;Username=postgres;Password=postgres"));

// using (var context = new AppDbContext(options))
// {
//     var orders = context.Orders
//         .Where(o => o.CustomerId == 123) // example filter
//         .ToList();

//     foreach (var order in orders)
//     {
//         Console.WriteLine($"Order Id: {order.Id}, Product Id: {order.ProductId}");
//     }
// }

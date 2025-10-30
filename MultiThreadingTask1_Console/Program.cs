


internal class Program
{
     static async Task Main(string[] args)
    {
        var usertask = GetUsersAsync();
        var orderstask = GetOrdersAsync();
        var producttask = GetProductsAsync();


        await Task.WhenAll(usertask, orderstask, producttask);

        var users= usertask.Result;
        var orders = orderstask.Result; 
        var products = producttask.Result;
        Console.WriteLine($"Users: {string.Join(", ", users)}");
        Console.WriteLine($"Orders: {string.Join(", ", orders)}");
        Console.WriteLine($"Products: {string.Join(", ", products)}");



    }

    private static async Task<string[]> GetProductsAsync()
    {
        await Task.Delay(300);
        return new[] { "Apple", "Mango", "Orange" }; 
    }

    static async Task<string[]> GetOrdersAsync()
    {
        await Task.Delay(300);
        return new[] {"Order1","Order2"};
    }

    static async Task<string[]> GetUsersAsync()
    {
        await Task.Delay(1000);
       return new[] {"Ali","Akhil","Shiv"} ;
    }
}
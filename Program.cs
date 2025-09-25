using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

//IComparable
class Product : IComparable<Product>
{
    public string? Name { get; set; }
    public int Price { get; set; }
    public int CompareTo(Product? other)
    {
        if (other == null) return 1;
        return Price.CompareTo(other.Price);
    }
}

class Program
{
    static void Main()
    {
        var product = new List<Product>
        {
            new Product { Name = "Laptop", Price = 1000 },
            new Product { Name = "Smartphone", Price = 700 },
            new Product { Name = "Tablet", Price = 400 }
        };
        product.Sort();
        foreach (var p in product)
        {
            Console.WriteLine(p.Name);
        }
    }
} 
// Download file async
class Program
{
    static async Task DownloadFileAsync(string fileName, int delay)
    {
        Console.WriteLine($"Starting download of {fileName}...");
        await Task.Run(() => Thread.Sleep(delay));
        Console.WriteLine($"{fileName} downloaded.");
    }
    static async Task Main()
    {
        await DownloadFileAsync("4796.msi", 5000);
    }
}*/
//LINQ
class Person
{
    public string? Name { get; set; }
    public int Age { get; set; }
}

class Program
{
    static void Main()
    {
        var people = new List<Person>
        {
            new Person { Name = "Alice", Age = 30 },
            new Person { Name = "Bob", Age = 25 },
            new Person { Name = "Charlie", Age = 35 },
            new Person { Name = "David", Age = 40 },
            new Person { Name = "Eve", Age = 28 },
            new Person { Name = "Frank", Age = 33 }
        };

        var names = people.Where(p => p.Age >= 30).OrderBy(p => p.Name).Select(p => p.Name);
        foreach (var name in names)
        {
            Console.WriteLine(name);
        }
    }
}
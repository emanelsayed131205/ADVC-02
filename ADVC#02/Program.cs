namespace ADVC_02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Product> catalog = new List<Product>
            {
                new Product { Id = 1, Name = "Laptop", Category = "Electronics", Price = 1200, Stock = 10 },
                new Product { Id = 2, Name = "Phone", Category = "Electronics", Price = 800, Stock = 25 },
                new Product { Id = 3, Name = "T-Shirt", Category = "Clothing", Price = 30, Stock = 100 },
                new Product { Id = 4, Name = "Jeans", Category = "Clothing", Price = 60, Stock = 50 },
                new Product { Id = 5, Name = "Chocolate", Category = "Food", Price = 5, Stock = 200 },
                new Product { Id = 6, Name = "Coffee Beans", Category = "Food", Price = 15, Stock = 80 },
                new Product { Id = 7, Name = "C# Book", Category = "Books", Price = 45, Stock = 30 },
                new Product { Id = 8, Name = "Novel", Category = "Books", Price = 20, Stock = 60 },
                new Product { Id = 9, Name = "Headphones", Category = "Electronics", Price = 150, Stock = 40 },
                new Product { Id = 10, Name = "Jacket", Category = "Clothing", Price = 120, Stock = 15 }
            };

            #region Task1 smart product search


            Console.WriteLine("--- Electronics ---");
            var electronics = SearchProducts(catalog, p => p.Category == "Electronics");
            electronics.ForEach(p => Console.WriteLine($"{p.Name} - ${p.Price} (Stock: {p.Stock})"));

            Console.WriteLine("\n--- Under $50 ---");
            var under50 = SearchProducts(catalog, p => p.Price < 50);
            under50.ForEach(p => Console.WriteLine($"{p.Name} - ${p.Price} (Stock: {p.Stock})"));

            Console.WriteLine("\n--- In Stock ---");
            var inStock = SearchProducts(catalog, p => p.Stock > 0);
            inStock.ForEach(p => Console.WriteLine($"{p.Name} - ${p.Price} (Stock: {p.Stock})"));

            Console.WriteLine("\n--- Clothing Under $100 ---");
            var clothingUnder100 = SearchProducts(catalog, p => p.Category == "Clothing" && p.Price < 100);
            clothingUnder100.ForEach(p => Console.WriteLine($"{p.Name} - ${p.Price} (Stock: {p.Stock})"));
            #endregion

            #region Task 3.1 print reports using action 

            Console.WriteLine("\n--- Short Report ---");
            PrintReport(catalog, p => Console.WriteLine($"{p.Name} - ${p.Price}"));

            Console.WriteLine("\n--- Detailed Report ---");
            PrintReport(catalog, p => Console.WriteLine($"[{p.Category}] {p.Name} | Price: ${p.Price} | Stock: {p.Stock}"));
            #endregion

            #region Task 3.2 transform products using fun

            Console.WriteLine("\n--- Summary List ---");
            var summaryList = TransformProducts(catalog, p => $"{p.Name} (${p.Price})");
            summaryList.ForEach(Console.WriteLine);

            Console.WriteLine("\n--- Price Labels ---");
            var priceLabels = TransformProducts(catalog, p => $"{p.Name}: {(p.Price > 100 ? "Expensive!" : "Affordable")}");
            priceLabels.ForEach(Console.WriteLine);
            #endregion

            #region Task 3.3 filter product using predicate

            Console.WriteLine("\n--- Low-Stock Alert ---");
            var lowStock = FilterProducts(catalog, p => p.Stock < 20);
            lowStock.ForEach(p => Console.WriteLine($"[LOW STOCK] {p.Name}: only {p.Stock} left!"));
        }

            #endregion

            #region implementation 
            // Task 1
        public static List<Product> SearchProducts(List<Product> products, Func<Product, bool> filter)
        {
            List<Product> result = new List<Product>();
            foreach (var product in products)
            {
                if (filter(product))
                    result.Add(product);
            }
            return result;
        }

        // Task 3.1
        public static void PrintReport(List<Product> products, Action<Product> printAction)
        {
            foreach (var product in products)
            {
                printAction(product);
            }
        }

        // Task 3.2
        public static List<TResult> TransformProducts<TResult>(List<Product> products, Func<Product, TResult> transformer)
        {
            List<TResult> result = new List<TResult>();
            foreach (var product in products)
            {
                result.Add(transformer(product));
            }
            return result;
        }

        // Task 3.3
        public static List<Product> FilterProducts(List<Product> products, Predicate<Product> predicate)
        {
            List<Product> result = new List<Product>();
            foreach (var product in products)
            {
                if (predicate(product))
                    result.Add(product);
            }
            return result;
        }
            #endregion
    }
  
}

namespace FileHandlingAssignmentProduct
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Product> products = new List<Product>();

            Console.WriteLine("Enter details for 10 products:");

            for (int i = 1; i <= 2; i++)
            {
                Product p = new Product();

                Console.WriteLine($"\nProduct {i}");

                Console.Write("Product Id: ");
                p.ProductId = int.Parse(Console.ReadLine());

                Console.Write("Product Name: ");
                p.ProductName = Console.ReadLine();

                Console.Write("Product Price: ");
                p.ProductPrice = decimal.Parse(Console.ReadLine());

                Console.Write("Quantity: ");
                p.Qty = int.Parse(Console.ReadLine());

                products.Add(p);
            }

            string filePath = "product.csv";
            if (!File.Exists(filePath))
            {
                File.Create(filePath).Close();
            }
            foreach (Product pr in products)
            {
                string AllProduct = $"{pr.ProductId},{pr.ProductName},{pr.ProductPrice},{pr.Qty}\n";
                File.AppendAllText(filePath, AllProduct);
            }



            Console.WriteLine("\nProduct details successfully saved to product.csv");
            Console.ReadKey();
        }
    }
    
}

namespace ConsoleAppFileHandlingAssignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string filePath = "Books.txt";

            if (!File.Exists(filePath))
            {
                FileStream fs = File.Create(filePath);
                fs.Close();
                Console.WriteLine("File Created");
            }
            string contents = "Chandhana";
            File.AppendAllText(filePath, contents);
            Console.WriteLine("Data written to the file.");
            string text = File.ReadAllText(filePath);

            if (text.Length >= 7)
            {
                string result = text.Substring(2, 5);
                Console.WriteLine(result);
            }
            else
            {
                Console.WriteLine("File does not contain enough characters.");
            }

            Console.ReadKey();
        }
    
    }
}

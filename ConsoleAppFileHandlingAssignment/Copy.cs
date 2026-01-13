using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppFileHandlingAssignment
{
    public class Copy
    {
        static void Main()
        {
            Console.Write("Enter source file path: ");
            string sourcePath = Console.ReadLine();   // eg:C:\Files\a.txt

            Console.Write("Enter destination file path: ");
            string destinationPath = Console.ReadLine();   //eg: D:\Backup\a.txt

            if (File.Exists(sourcePath))
            {
                File.Copy(sourcePath, destinationPath, true);
                Console.WriteLine("File copied successfully.");
            }
            else
            {
                Console.WriteLine("Source file not found.");
            }
            Console.ReadKey();
        }

        //OR
        /*
         * static void Main(string[] args)
        {
            string filePathOriginl = "Original.txt";
            string filePathCopy = "Copy.txt";
            if (!File.Exists(filePathOriginl))
            {
                File.Create(filePathOriginl).Close();
                string Data = "Original File Text";
                File.WriteAllText(filePathOriginl, Data);
                Console.WriteLine("Original File Created");
            }
            File.Copy(filePathOriginl, filePathCopy);
            Console.WriteLine("Copy is Done");
            Console.ReadKey();
            
        }
          */
    }
}

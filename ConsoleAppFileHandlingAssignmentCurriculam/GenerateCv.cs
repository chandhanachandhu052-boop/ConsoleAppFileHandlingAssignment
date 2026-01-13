using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppFileHandlingAssignmentCurriculam
{
    public class GenerateCv
    {
        public static void Main(string[] args)
        {
            // Folder path
            string folderPath = "CV_Folder";

            // Create folder if it does not exist
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }
            // Entity object
            Person personOne = new Person();
            Console.Write("Enter Name: ");
            personOne.Name = Console.ReadLine();

            Console.Write("Enter Location: ");
            personOne.Location = Console.ReadLine();

            Console.Write("Enter Qualification: ");
            personOne.Qualification = Console.ReadLine();

            Console.Write("Enter Skills: ");
            personOne.Skills = Console.ReadLine();

            // File name = Name + Location
            string fileName = personOne.Name + "_" + personOne.Location + ".txt";
            string fullPath = Path.Combine(folderPath, fileName);

            // Create CV text file
            using (StreamWriter writer = new StreamWriter(fullPath))
            {
                writer.WriteLine("CURRICULUM VITAE");
                writer.WriteLine("--------------------");
                writer.WriteLine("Name        : " + personOne.Name);
                writer.WriteLine("Location    : " + personOne.Location);
                writer.WriteLine("Qualification: " + personOne.Qualification);
                writer.WriteLine("Skills      : " + personOne.Skills);
            }

            Console.WriteLine("CV generated successfully!");
            Console.ReadKey();

        }
    }
}

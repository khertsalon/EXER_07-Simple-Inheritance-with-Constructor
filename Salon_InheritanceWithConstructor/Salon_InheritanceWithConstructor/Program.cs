using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Salon_InheritanceWithConstructor
{
    internal class Program
    {
        static void Main(string[] args)
        { // Instantiate RegularStudent object
            RegularStudent regularStudent = new RegularStudent("Khert Khen Salon", "Information Technology", "IT-306");

            // Instantiate IrregularStudent object
            IrregularStudent irregularStudent = new IrregularStudent("Carls Belleza", "Computer Science", 12);

            // Display student information for both objects
            Console.WriteLine("=== Regular Student Information ===");
            regularStudent.BasicInfo();
            regularStudent.SectionEnrolled();

            Console.WriteLine("\n=== Irregular Student Information ===");
            irregularStudent.BasicInfo();
            irregularStudent.EnrolledSemUnits();

            Console.ReadLine();
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Salon_InheritanceWithConstructor
{
    internal class Student
    {
        // Fields
        public string Name { get; set; }
        public string Program { get; set; }

        // Constructor
        public Student(string name, string program)
        {
            Name = name;
            Program = program;
        }

        // Method
        public virtual void BasicInfo()
        {
            Console.WriteLine($"Name: {Name}");
            Console.WriteLine($"Program: {Program}");
        }
    }

    // Derived class 1
    class RegularStudent: Student
    {
        // Field
        public string Section { get; set; }

        // Constructor - calls base class constructor
        public RegularStudent(string name, string program, string section)
            : base(name, program)
        {
            Section = section;
        }

        // Method
        public void SectionEnrolled()
        {
            Console.WriteLine($"Section: {Section}");
        }
    }

    // Derived class 2
    class IrregularStudent : Student
    {
        // Field
        public int UnitsEnrolled { get; set; }

        // Constructor - calls base class constructor
        public IrregularStudent(string name, string program, int unitsEnrolled)
            : base(name, program)
        {
            UnitsEnrolled = unitsEnrolled;
        }

        // Method
        public void EnrolledSemUnits()
        {
            Console.WriteLine($"Units Enrolled: {UnitsEnrolled}");
        }
    }
}

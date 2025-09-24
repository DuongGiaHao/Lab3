using System;
using System.ComponentModel.Design;

namespace Lab3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Student student1 = new Student();
            Student student2 = new Student(1, "Alice", "Smith", new DateTime(2000, 5, 15));
            Console.WriteLine("Student 1 Info:");
            student1.DisplayInfo();
            Console.WriteLine();
            Console.WriteLine("Student 2 Info:");
            student2.DisplayInfo();
            
            
            Console.WriteLine("Total students: " + Student.TotalStudent);
        }
    }
}

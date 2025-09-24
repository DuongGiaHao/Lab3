using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab3
{
    public class Student
    {
        public static int TotalStudent { get; private set; } = 0;
        int StudentID { get; set; }
        string FirstName { get; set; }
        string LastName { get; set; }
        DateTime? DateOfBirth { get; set; }
        DateTime EnrollmentDate { get; set; } = DateTime.Now;
        public Student()
        {
            TotalStudent++;
            StudentID = 0;
            FirstName = "John";
            LastName = "Doe";
            DateOfBirth = null;
        } 

        public Student(int studentID, string firstName, string lastName, DateTime dateOfBirth)
        {
            TotalStudent++;
            StudentID = studentID;
            FirstName = firstName;
            LastName = lastName;
            DateOfBirth = dateOfBirth;
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"Student ID: {StudentID}");
            Console.WriteLine($"First Name: {FirstName}");
            Console.WriteLine($"Last Name: {LastName}");
            Console.WriteLine($"Date of Birth: {(DateOfBirth.HasValue ? DateOfBirth.Value.ToShortDateString() : "N/A")}");
            Console.WriteLine($"Enrollment Date: {EnrollmentDate.ToShortDateString()}");
        }

    }
}

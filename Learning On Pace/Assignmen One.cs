using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment  
{
    public class Student
    {
        public string FirstName;
        public string LastName;
        public int Age;
        public string Department;
        public string Level;

        public Student (string firstName, string lastName, int age, string department, string level)
        {
            FirstName = firstName;
            LastName = lastName;
            Age = age;
            Department = department;
            Level = level;

        }
        public void DisplayStudentInfo()
{
    Console.WriteLine("\nStusent Information");
    Console.WriteLine("First Name: " + FirstName);
    Console.WriteLine("last Name: " + LastName);
    Console.WriteLine("Age: " + Age);
    Console.WriteLine("Department: " + Department);
    Console.WriteLine("Level: " + Level);

    Console.ReadLine ();
}
    }
}

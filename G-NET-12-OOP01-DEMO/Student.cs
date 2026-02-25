using System;
using System.Collections.Generic;
using System.Text;

namespace G_NET_12_OOP01_DEMO
{
    internal class Student
    {
        //private string? _name; // field by default is private
        public int Age { get; set; } // property 
        public string? Name { get; set; }

        #region Constructors 
        // Constructor : special method that is called when an instance of the class is created
        public Student() : this(17)
        {
        }
        public Student(string name, int age)
        {
            Name = name;
            Age = age;
        }
        public Student(int age) : this("Unknown", age) // constructor chaining
        {
            //Age = age;
        }
        #endregion

        #region Methods 
        public void Introduce()
        {
            Console.WriteLine($"Hi, I'm {Name}, {Age} years old.");
        }

        public int GetBirthYear()
        {
            return DateTime.Now.Year - Age;
        }

        public static void WelcomeMessage()
        {
            Console.WriteLine("Welcome to the Student Management System!");
        }
        #endregion

    }
}

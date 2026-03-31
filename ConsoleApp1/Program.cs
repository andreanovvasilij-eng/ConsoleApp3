using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
        }
        class Student
        {
            public string Name;
            public int Age;
            public string Group;
            public bool AverageGrade;
            static public int TotalStudents;
            public Student() 
            {
                Name = "Неизвестно";
                Age = 18;
                Group = "Неизвестно";
                AverageGrade = false;   
            }
            public Student(string name)
            {
                Name = name;
            }
            public Student(string name, int age) : this() 
            {
                Age = age;
            }
            public Student(string name, int age, string group, bool averageGrade) : this(name, age)
            {
                Group = group;
                AverageGrade = averageGrade;
            }
            public static int GetTotalStudents()
            {
                return TotalStudents;
            }
            public void printInfo()
            {
                Console.WriteLine("Имя " + Name);
                Console.WriteLine("");


            }
        }
    }
}

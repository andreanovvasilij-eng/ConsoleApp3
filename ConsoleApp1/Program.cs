using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Student student0 = new Student();
            student0.printInfo(); Console.WriteLine();

            Student student = new Student("Василий");
            student.printInfo(); Console.WriteLine();

            Student student1 = new Student("Василий",18);
            student1.printInfo(); Console.WriteLine();

            Student student2 = new Student("Василий", 18, "224", 0);
            student2.printInfo(); Console.WriteLine();

            Console.WriteLine("Всего студентов " + Student.GetTotalStudents());

        }
        class Student
        {
            public string Name;
            public int Age;
            public string Group;
            public double AverageGrade;
            static public int TotalStudents;
            public Student() 
            {
                Name = "Неизвестно";
                Age = 18;
                Group = "Неизвестно";
                AverageGrade = 0;   
            }
            public Student(string name) : this()
            {
                Name = name;
            }
            public Student(string name, int age) : this(name) 
            {
                Age = age;
            }
            public Student(string name, int age, string group, double averageGrade) : this(name, age)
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
                Console.WriteLine("Возраст " + Age);
                Console.WriteLine("Группа " + Group);
                Console.WriteLine("Средний балл " + AverageGrade);
                TotalStudents++;                                                                                                                                                       }
        }
    }
}

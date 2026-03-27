using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _27._03._2026
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Student student1 = new Student();
            Student student2 = new Student("Anna");
            Student student3 = new Student("Ivan", 21,"224");

            student1.PrintInfo();
            student2.PrintInfo();
            student3.PrintInfo();
        }
    }
    class Student
    {
        public string Name;
        public int Age;
        public string Group;

        //конструктор без параметров 
        public Student()
        {
            Name = "Неизвестно";
            Age = 0;
            Group = "Неизвестна";
            Console.WriteLine("Создан студент по умолчанию");
        }
        //конснтруктор с именем
        public Student(string name) : this()
        {
            Name = name;
            Console.WriteLine("Присвоено имя");
        }
        //конструктор со всеми параметрами
        public Student(string name,int age, string group)
        {
            Name = name;
            Age = age;
            Group = group;
            Console.WriteLine("Заполнены все поля студента");

        }
        public void PrintInfo()
        {
            Console.WriteLine($"Имя студента: {Name}. Возраст: {Age}. Группа, в которой учится: {Group}.");
        }
    }
}

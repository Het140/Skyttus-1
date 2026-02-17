using System;
using System.Collections.Generic;

class Student
{
    public int StudentId { get; set; }
    public string Name { get; set; }
    public string Department { get; set; }
    public int Year { get; set; }
    public int Marks { get; set; }

    public Student(int id, string name, string dept, int year, int marks)
    {
        StudentId = id;
        Name = name;
        Department = dept;
        Year = year;
        Marks = marks;
    }

    public void Display()
    {
        Console.WriteLine($"{StudentId} | {Name} | {Department} | Year {Year} | {Marks}");
    }
}

class Program
{
    static void Main()
    {
        List<Student> students = new List<Student>()
        {
            new Student(1, "Het", "IT", 4, 99),
            new Student(2, "Sujal", "Mechanical", 4, 91),
            new Student(3, "Jay", "CSE", 3, 74),
            new Student(4, "Preet", "CSE", 4, 88),
            new Student(5, "Heli", "IT", 4, 89)
        };

        int choice;

        do
        {
            Console.WriteLine("\n----- Student Menu -----");
            Console.WriteLine("1. Display all students");
            Console.WriteLine("2. Students with marks > 75");
            Console.WriteLine("3. Sort students by marks");
            Console.WriteLine("4. Display top 3 scorers");
            Console.WriteLine("5. Exit");
            Console.Write("Enter your choice: ");

            choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    Console.WriteLine("\n--- All Students ---");
                    foreach (var s in students)
                        s.Display();
                    break;

                case 2:
                    Console.WriteLine("\n--- Marks > 75 ---");
                    foreach (var s in students)
                    {
                        if (s.Marks > 75)
                            s.Display();
                    }
                    break;

                case 3:
                    students.Sort((a, b) => b.Marks.CompareTo(a.Marks));
                    Console.WriteLine("\n--- Sorted by Marks ---");
                    foreach (var s in students)
                        s.Display();
                    break;

                case 4:
                    students.Sort((a, b) => b.Marks.CompareTo(a.Marks));
                    Console.WriteLine("\n--- Top 3 Scorers ---");
                    for (int i = 0; i < 3 && i < students.Count; i++)
                        students[i].Display();
                    break;

                case 5:
                    Console.WriteLine("Exiting program...");
                    break;

                default:
                    Console.WriteLine("Invalid choice! Try again.");
                    break;
            }

        } while (choice != 5);
    }
}


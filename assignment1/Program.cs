using System;
using System.Collections.Generic;
class StudentDetails
{
    public int StudentId;
    public string Name;
    public string Department;
    public int Marks;
}

class Program
{
    static void Main()
    {
        List<StudentDetails> students = new List<StudentDetails>();

        Console.Write("Enter number of students: ");
        int n = int.Parse(Console.ReadLine());

        // 1. Accept student details
        for (int i = 0; i < n; i++)
        {
            Console.WriteLine($"\nEnter details for Student {i + 1}");

            StudentDetails s = new StudentDetails();

            Console.Write("Student ID: ");
            s.StudentId = int.Parse(Console.ReadLine());

            Console.Write("Name: ");
            s.Name = Console.ReadLine();

            Console.Write("Department: ");
            s.Department = Console.ReadLine();

            Console.Write("Marks: ");
            s.Marks = int.Parse(Console.ReadLine());

            students.Add(s);
        }

        // 2. Display all student records
        Console.WriteLine("\n--- All Student Records ---");
        foreach (var s in students)
        {
            Console.WriteLine($"{s.StudentId} | {s.Name} | {s.Department} | {s.Marks}");
        }

        // 3. Display only name and department
        Console.WriteLine("\n--- Name and Department ---");
        foreach (var s in students)
        {
            Console.WriteLine($"{s.Name} - {s.Department}");
        }

        // 4. Students with marks > 75
        Console.WriteLine("\n--- Students with Marks > 75 ---");
        foreach (var s in students)
        {
            if (s.Marks > 75)
            {
                Console.WriteLine($"{s.Name} - {s.Marks}");
            }
        }

        // 5. Students from specific department
        Console.Write("\nEnter department to search: ");
        string dept = Console.ReadLine();

        Console.WriteLine($"\n--- Students from {dept} Department ---");
        foreach (var s in students)
        {
            if (s.Department.Equals(dept, StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine($"{s.Name} - {s.Marks}");
            }
        }

        // 6. Sort students by marks (descending)
        students.Sort((a, b) => b.Marks.CompareTo(a.Marks));

        Console.WriteLine("\n--- Students Sorted by Marks (Descending) ---");
        foreach (var s in students)
        {
            Console.WriteLine($"{s.Name} - {s.Marks}");
        }

        // 7. Display top scorer
        Console.WriteLine("\n--- Top Scorer ---");
        if (students.Count > 0)
        {
            StudentDetails top = students[0];
            Console.WriteLine($"{top.Name} | {top.Department} | {top.Marks}");
        }

        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }
}


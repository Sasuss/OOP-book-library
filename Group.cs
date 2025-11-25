using System;
using System.Collections.Generic;
using System.Text;

namespace StudentStats
{
    internal class Group()
    {
        private List<Student> students = new List<Student>();
        
        public void AddStudent(Student student)
        {
            students.Add(student);
        }

        public void PrintAllStudents()
        {
            foreach (Student student in students)
            {
                student.PrintGrades();
                Console.WriteLine($"Průměr + {student.CalcAvgGrade()}");
            }
        }

        public void FindStudent(string studentName)
        {
            foreach (Student student in students)
            {
                if (student.Name.Equals(studentName, StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine(student.PrintGrades);
                    return;
                }
            }
        }
    }
}

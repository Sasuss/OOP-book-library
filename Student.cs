using System;
using System.Collections.Generic;
using System.Text;

namespace StudentStats
{
    internal class Student(string name, string surname)
    {
        private string name = name;
        private string surname = surname;
        private List<int> grades = new List<int>();

        public string Name
        {
            get { return name; }
            set
            {

                if (string.IsNullOrEmpty(value))
                {
                    throw new ArgumentNullException("Name cant be NULL");
                }
                name = value;
            }
        }
    

    public void AddGrade(int grade)
        {
            if (grade >= 1 && grade <= 5)
            {
                grades.Add(grade);
            } else
            {
                throw new ArgumentException("Grade must be valid grade 1-5");
            }
        }
        
    public void PrintGrades()
        {
            if (grades.Count == 0) {
                Console.WriteLine("student nema znamky");
            } else
            {
                Console.WriteLine($"Znamky studenta {Name}: {string.Join(", ", grades)} ");
            }

        }
    public double CalcAvgGrade()
        {
            if (grades.Count == 0) {  return 0; }
            return grades.Sum() / grades.Count; 
        }
    }
}

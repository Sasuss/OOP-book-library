using StudentStats;

Student student = new Student("john", "pork");
try
{
    student.Name = "smegma";
} catch (ArgumentException ex)
{
    Console.WriteLine(ex);
}

student.AddGrade(5);
student.AddGrade(3);
Console.WriteLine(student.CalcAvgGrade());


    
Group studentGroup = new Group();

studentGroup.AddStudent(student);

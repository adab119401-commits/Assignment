// See https://aka.ms/new-console-template for more information
using Assignment;

Console.WriteLine("Hello, Welcome to GNS 101 Student Tracker App!");
Console.WriteLine();

StudentMethod method = new StudentMethod();
method.DisplayStudentList();
method.Score70AndAbove();
method.Score50AndBelow();
method.OrderByScore();
method.OrderByFullName();
method.highestScore();
method.LowestScore();
method.AverageScore();
method.TotalScore();
method.TotalNumberOfAll();
method.DepartmentCount();
method.Age18To25();
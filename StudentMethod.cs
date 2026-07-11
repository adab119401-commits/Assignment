using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment
{
    internal class StudentMethod
    {
        List<Students> students = new List<Students>
{
    new Students { StudentId = "CS101" , FullName = "John Ade", Age = 20, Gender = "M", Department = "Computer Science", Score = 49, Email = "adejohn@outlook.com"},
    new Students { StudentId = "SLT426", FullName = "Shade Adu", Age = 22, Gender = "F", Department = "Science Lab Tech", Score = 91, Email = "shadeadu@gmail.com"},
    new Students { StudentId = "CE122" , FullName = "Tade Bright", Age = 17, Gender = "M", Department = "Civil Engineering", Score = 95, Email ="bright@outlook.com"},
    new Students { StudentId = "PE315" , FullName = "Tope James", Age = 22, Gender = "F", Department = "Petrochemical Engineering", Score = 70, Email = "tjames@.gmailcom"},
    new Students { StudentId = "FS005" , FullName = "Murphy Gbonju", Age = 27, Gender = "M", Department = "Food Science", Score = 30, Email = "murfmurf@gmail.com"},
    new Students { StudentId = "CS111" , FullName = "Temi Tope", Age = 29, Gender = "F", Department = "Computer Science", Score = 64, Email = "tems@outlook.com"},
    new Students { StudentId = "SLT212" , FullName = "Benson Wills", Age = 21, Gender = "M", Department = "Science Lab Tech", Score = 50, Email = "benwilss@gmail.com"},
    new Students { StudentId = "CE008" , FullName = "George Agbani", Age = 18, Gender = "M", Department = "Civil Engineering", Score = 69, Email = "agbanigeorge@yahoo.com"},
    new Students { StudentId = "PE079" , FullName = "Lionel Messi", Age = 25, Gender = "M", Department = "Petrochemical Engineering", Score = 88, Email = "lmgoat@gmail.com"},
    new Students { StudentId = "FS056" , FullName = "Christian Ronaldo", Age = 23, Gender = "M", Department = "Food Science", Score = 73, Email = "crgoat@outlook.com"},
    new Students { StudentId = "CS029" , FullName = "Abby Alabi", Age = 25, Gender = "F", Department = "Computer Science", Score = 89, Email = "abby@yahoo.com"},
    new Students { StudentId = "SLT014" , FullName = "Ope Fetus", Age = 22, Gender = "F", Department = "Science Lab Tech", Score = 90, Email = "festop@gmail.com"},
    new Students { StudentId = "CE067" , FullName = "Yinka Aribidesi", Age = 19, Gender = "F", Department = "Civil Engineering", Score = 77, Email = "kingdomari@gmail.com"},
    new Students { StudentId = "PE200" , FullName = "Yemi Aina", Age = 19, Gender = "F", Department = "Petrochemical Engineering", Score = 67, Email = "ainay@gmail.com"},
    new Students { StudentId = "FS099" , FullName = "Ade Love", Age = 19, Gender = "M", Department = "Food Science", Score = 58, Email = "adelove@yahoo.com"},
    new Students { StudentId = "CS001" , FullName = "John Doe", Age = 23, Gender = "M", Department = "Computer Science", Score = 24, Email = "johndoe@yahoo.com"},
    new Students { StudentId = "SLT006" , FullName = "Folarin Jasope", Age = 20, Gender = "F", Department = "Science Lab Tech", Score = 50, Email = "folasope@outlook.com"},
    new Students { StudentId = "CE311" , FullName = "Agba Ken", Age = 22, Gender = "M", Department = "Civil Engineering", Score = 56, Email = "agbaken@outlook.com"},
    new Students { StudentId = "PE161" , FullName = "Grace Emeka", Age = 21, Gender = "F", Department = "Petrochemical Engineering", Score = 94, Email = "emgrace@gmai.com"},
    new Students { StudentId = "FS017" , FullName = "Chioma David", Age = 20, Gender = "F", Department = "Food Science", Score = 44, Email = "chioms@gmail.com"},
};


        public void DisplayStudentList()
        {
            Console.WriteLine();
            Console.WriteLine("-------------------1. STUDENT LIST-------------------");

            foreach (var student in students)
                Console.WriteLine($"Student ID: {student.StudentId}, Full Name: {student.FullName}, Age: {student.Age}, Gender: {student.Gender}, Department: {student.Department}, Score: {student.Score}, Email: {student.Email}");
        }


        public void Score70AndAbove()
        {
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine("-------------------2. Score 70 And Above-------------------");

            var score70AndAbove = students.Where(s => s.Score >= 70).ToList();
            foreach (var student in score70AndAbove)
                Console.WriteLine($"Full Name: {student.FullName}, Department: {student.Department}, Score: {student.Score}");
        }


        public void Score50AndBelow()
        {
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine("-------------------3. Score 50 And Below-------------------");
            var scoreBelow50 = students.Where(s => s.Score < 50).ToList();
            foreach (var student in scoreBelow50)
                Console.WriteLine($"Full Name: {student.FullName}, Department: {student.Department}, Score: {student.Score}");
        }


        public void OrderByScore()
        {
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine("-------------------4. Order By Score-------------------");
            var orderByScore = students.OrderByDescending(s => s.Score).ToList();
            foreach (var student in orderByScore)
                Console.WriteLine($"Full Name: {student.FullName}, Department: {student.Department}, Score: {student.Score}");
        }


        public void OrderByFullName()
        {
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine("-------------------5. Order By Full Name-------------------");
            var orderByFullName = students.OrderBy(s => s.FullName).ToList();
            foreach (var student in orderByFullName)
                Console.WriteLine(student.FullName);
        }


        public void highestScore()
        {
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine("-------------------6. Highest Score By Full Name-------------------");
            var highestScore = students.OrderByDescending(s => s.Score).First();
            Console.WriteLine($" Best Student: {highestScore.FullName}, Department: {highestScore.Department}, Best Score: {highestScore.Score}");
        }


        public void LowestScore()
        {
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine("-------------------7. Lowest Score By Full Name-------------------");
            var lowestScore = students.OrderByDescending(s => s.Score).Last();
            Console.WriteLine($" Last-Placed Student: {lowestScore.FullName}, Department: {lowestScore.Department}, Lowest Score: {lowestScore.Score}");
        }


        public void AverageScore()
        {
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine("-------------------8. Average Score -------------------");

            var averageScore = students.Average(s => s.Score);
            Console.WriteLine($" Average Score: {averageScore}");
        }


        public void TotalScore()
        {
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine("-------------------9. Total Score Of All-------------------");

            var TotalScore = students.Sum(s => s.Score);
            Console.WriteLine($" Total Score = {TotalScore}");
        }



        public void TotalNumberOfAll()
        {
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine("-------------------10. Total Number Of All-------------------");

            var TotalNumber = students.Count();
            Console.WriteLine($" Total Number of Student In GNS101 Class: {TotalNumber}");
        }


        public void DepartmentCount()
        {
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine("-------------------11. Total Number Of Students In Each Department-------------------");

            var DepartmentCount = students.GroupBy(s => s.Department);
            foreach (var group in DepartmentCount)
                Console.WriteLine($" Department: {group.Key}, Count: {group.Count()}");
        }

        public void Age18To25()
        {
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine("-------------------12. Total Number Of Students Between Ages 18 - 25-------------------");

            var Age18To25 = students.Where(s => s.Age >= 18 && s.Age <= 25).ToList();
            foreach (var student in Age18To25)
                Console.WriteLine($"Full Name: {student.FullName}, Department: {student.Department}, Age: {student.Age}");
        }
        }
}
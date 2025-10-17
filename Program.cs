using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Runtime.Remoting.Contexts;

namespace HomeworkEntities
{
    class Program
    {
        static void Main(string[] args)
        {

        }
    }
    // Сущность "Курс"
    public class Course
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int DurationInHours { get; set; }
        public decimal Price { get; set; }
    }

    // Сущность "Преподаватель"
    public class Teacher
    {
        public int ID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string MiddleName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }

        // Внешний ключ на курс
        public int CourseID { get; set; }
        public Course Course { get; set; }
    }

    // Сущность "Студент"
    public class Student
    {
        public int ID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string MiddleName { get; set; }
        public string Email { get; set; }
        public DateTime EnrollmentDate { get; set; }
    }
    public class Review
    {
        public int ID { get; set; }
        public int CourseID { get; set; }
        public Course Course { get; set; }
        public int StudentID { get; set; }
        public Student Student { get; set; }
        public int Rating { get; set; } // от 0 до 10
        public string Comment { get; set; }
    }
}
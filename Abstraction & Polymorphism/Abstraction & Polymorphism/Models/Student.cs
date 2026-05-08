using System;
using System.Collections.Generic;
using System.Text;

namespace Abstraction___Polymorphism.Models
{
    public class Student
    {
        private static int _id = 0;
        public int Id { get; private set; }
        public string FullName { get; set; }
        public double Point { get; set; }

        public Student(string fullname, double point)
        {
            _id++;
            Id = _id;
            Point = point;
            FullName = fullname;
        }

        public void StudentInfo()
        {
            Console.WriteLine($"Id: {Id} || StudentName: {FullName} || Point: {Point}");
        }
    }
}

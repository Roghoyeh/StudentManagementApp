using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagementApp
{
    internal class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public string Major {  get; set; }

        public Student(int id, string name, int age, string major)
        {
            Id = id;
            Name = name;
            Age = age;
            Major = major;
        }

    }
}

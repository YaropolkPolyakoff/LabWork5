using iEvacuatable;
using iPerformable;
using person;
using student;
using university;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace group
{
    public abstract class Group
    {
        private List<Student> students = new List<Student>();
        public string Name { get; set; }
        public int Capacity { get; set; }
        public int Count { get; set; }
        public Group(string name, int capacity)
        {
            Name = name;
            Capacity = capacity;
        }
        public void AddNewGroupMembers(Student student)
        {
            students.Add(student);
            Count ++;
            if (Count > Capacity) { university.OverCrowdInGroupDetected(); } 
        }
    }
}

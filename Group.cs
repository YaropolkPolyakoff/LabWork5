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
    public delegate void GroupOverflowHandler(string groupName, int maxCapacity);
    
    public abstract class Group
    {
        private List<Student> students = new List<Student>();
        public string Name { get; set; }
        public int Capacity { get; set; }
        public int Count { get; private set; }
        
        public event GroupOverflowHandler GroupOverflow;
        
        public Group(string name, int capacity)
        {
            Name = name;
            Capacity = capacity;
            Count = 0;
        }
        public void AddNewGroupMembers(Student student)
        {
            if (Count >= Capacity)
            {
                GroupOverflow?.Invoke(Name, Capacity);
            }
            else
            {
                students.Add(student);
                Count++;
            }
        }
    }
}

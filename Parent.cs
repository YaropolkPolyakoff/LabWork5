using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;
using person;
using iDocumentable;
using iEvacuatable;
using iPerformable;

namespace parent
{

    public class Parent : Person
    {
        public override double Exp
        {
            get { return Exp; }
        }
        public Parent(string name)
        {
            Name = name;
        }
        public void MeetingStudents() 
        {
            Console.WriteLine($"Родитель {Name} ожидает своего студента у главного входа в университет.");
        }
        public override void working() {}
        public override void talking() {}
        public override void relaxing() {}
        public void CreateDocument() {}
        public void Evacuate() {}
        public void Perform() {}
        public override void DisplayInfo()
        {
            Console.WriteLine($"Имя: {Name}");
        }
    }
}

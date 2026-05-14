using computerClassRoom;
using lectureHall;
using person;
using professor;
using room;
using group;
using student;
using System;
using logger;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using iDocumentable;
using iEvacuatable;
using iPerformable;

namespace university
{
    public delegate void UniversityEvent();
    
    public class University
    {
        public string Name { get; set; }
        private List<Room> rooms = new List<Room>();
        private List<IPerformable> performables = new List<IPerformable> ();
        private List<IDocumentable> documentables = new List<IDocumentable>();
        private List<IEvacuatable> evacuatables = new List<IEvacuatable>();
        private List<Person> persons = new List<Person>();
        private List<Group> groups = new List<Group>();
        private Logger logger;
        
        public event UniversityEvent UniversityEvent;
        
        public University(string name)
        {
            Name = name;
            logger = new Logger();
            ComputerClassRoom A453 = new ComputerClassRoom("Аудитория 453", 25);
            LectureHall A440 = new LectureHall("Аудитория 440", 100);
            AddRoom(A453);
            AddRoom(A440);
        }
        private void AddRoom(Room room)
        {
            rooms.Add(room);
            evacuatables.Add(room);
        }
        
        public void AddGroup(Group group)
        {
            groups.Add(group);
            // Subscribe logger to group overflow event
            group.GroupOverflow += logger.LogGroupOverflow;
        }
        
        public void AddPerson(Person person)
        {
            persons.Add(person);
            if (person is IDocumentable documentable)

            {
                documentables.Add(documentable);
            }
            if (person is IPerformable perfomable)

            {
                performables.Add(perfomable);
            }
            if (person is IEvacuatable evacuatable)

            {
                evacuatables.Add(evacuatable);
            }
            
            // Subscribe logger to person birth date change events
            person.BirthDateChangeSuccess += logger.LogBirthDateChangeSuccess;
            person.BirthDateChangeError += logger.LogBirthDateChangeError;
        }
        private void ChangeDayState(bool isStudyDay)
        {
            foreach (var room in rooms)
                room.ReactToDayState(isStudyDay);
        }
        public void StartStudyDay()
        {
            Console.WriteLine($"{Name}: Начался учебный день");
            ChangeDayState(true);
            foreach (var person in persons)
                person.working();
        }

        public void EndStudyDay()
        {
            Console.WriteLine($"{Name}: Учебный день завершен");
            ChangeDayState(false);
            foreach (var person in persons)
            { 
                person.talking(); 
                person.relaxing(); 
            }
        }
        private void universityEvent() 
        {
            if (UniversityEvent != null)
            {
                UniversityEvent();
            }
        }
        

        public void EndOfClasses()
        {
            Console.WriteLine("Пары закончились!");
            universityEvent();
        }

        public void DoWork()
        {
            Console.WriteLine($"{Name}: Работа с документами");
            foreach (var documentable in documentables)
            {
                    documentable.CreateDocument();
            }
        }

        public void DoEvacuate()
        {
            Console.WriteLine($"{Name}: Объявлена эвакуация!");
            foreach (var evacuatable in evacuatables)
            {
                evacuatable.Evacuate();
            }
        }

        public void Celebrate()
        {
            Console.WriteLine($"{Name}: Празднование юбилея университета!");
            foreach (var performable in performables)
            {
                performable.Perform();
            }
        }
    }
}

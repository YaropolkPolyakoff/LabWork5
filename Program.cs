using student;
using professor;
using librarian;
using securityMemberOrCafeteriaWorker;
using university;
using parent;
using group;
using logger;

University university = new University("Сибирский госудраственный университет путей сообщения (СГУПС)");

Console.WriteLine("=== Демонстрация работы системы ===\n");

// Создание студентов
Student student1 = new Student("Ярослав", new DateTime(2023, 09, 01));
university.AddPerson(student1);

Student student2 = new Student("Иван", new DateTime(1990, 09, 03), new DateTime(2004, 01, 15));
university.AddPerson(student2);

Student student3 = new Student("Петр", new DateTime(2023, 09, 01));
university.AddPerson(student3);

Student student4 = new Student("Анна", new DateTime(2023, 09, 01));
university.AddPerson(student4);

// Создание преподавателей
Professor professor1 = new Professor("Василий", new DateTime(2021, 04, 02));
university.AddPerson(professor1);

Professor professor2 = new Professor("Аркадий", new DateTime(1970, 02, 03), new DateTime(1990, 02, 10));
university.AddPerson(professor2);

// Создание других сотрудников
Librarian librarian1 = new Librarian("Елизавета", new DateTime(2021, 04, 02));
university.AddPerson(librarian1);

Librarian librarian2 = new Librarian("Катерина", new DateTime(1973, 09, 01), new DateTime(1990, 03, 11));
university.AddPerson(librarian2);

SecurityMemberOrCafeteriaWorker SecurityMemberOrCafeteriaWorker1 = new SecurityMemberOrCafeteriaWorker("Елизавета", new DateTime(2021, 04, 02));
university.AddPerson(SecurityMemberOrCafeteriaWorker1);

SecurityMemberOrCafeteriaWorker SecurityMemberOrCafeteriaWorker2 = new SecurityMemberOrCafeteriaWorker("Катерина", new DateTime(1971, 10, 01), new DateTime(1990, 03, 20));
university.AddPerson(SecurityMemberOrCafeteriaWorker2);

// Демонстрация логирования изменения даты рождения
Console.WriteLine("\n=== 1. Демонстрация логирования изменения персональных данных ===");
Console.WriteLine("Попытка установить дату рождения студенту Ярослав:");
student1.BirthDate = new DateTime(2005, 10, 08);

Console.WriteLine("\nПопытка изменить дату рождения Ивану (уже установлена):");
student2.BirthDate = new DateTime(2003, 05, 20);

Console.WriteLine("\nПопытка установить дату рождения в будущем для Василия:");
professor1.BirthDate = new DateTime(2025, 12, 12);

Console.WriteLine("\nУспешная установка даты рождения для Василия:");
professor1.BirthDate = new DateTime(1984, 12, 12);

// Демонстрация работы учебного дня
Console.WriteLine("\n=== 2. Обычная работа университета ===");
university.StartStudyDay();
university.DoWork();
university.EndStudyDay();

// Демонстрация реакции родителей на окончание занятий
Console.WriteLine("\n=== 3. Реакция родителей на окончание занятий ===");
Parent parent1 = new Parent("Владимир");
Parent parent2 = new Parent("Мария");

university.UniversityEvent += parent1.MeetingStudents;
university.UniversityEvent += parent2.MeetingStudents;
university.EndOfClasses();

// Демонстрация контроля вместимости группы
Console.WriteLine("\n=== 4. Демонстрация контроля вместимости группы ===");
StudentGroup group1 = new StudentGroup("ИС-201", 2);
university.AddGroup(group1);

Console.WriteLine("Добавление студентов в группу с максимальной вместимостью 2 человека:");
group1.AddNewGroupMembers(student1);
Console.WriteLine($"Студент {student1.Name} добавлен в группу {group1.Name}");

group1.AddNewGroupMembers(student2);
Console.WriteLine($"Студент {student2.Name} добавлен в группу {group1.Name}");

Console.WriteLine("\nПопытка добавить третьего студента:");
group1.AddNewGroupMembers(student3);

Console.WriteLine("\nПопытка добавить четвертого студента:");
group1.AddNewGroupMembers(student4);

Console.WriteLine("\n=== Завершение демонстрации ===");
Console.ReadKey();

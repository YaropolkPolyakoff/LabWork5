using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace logger
{
    public class Logger
    {
        public void LogGroupOverflow(string groupName, int maxCapacity)
        {
            Console.WriteLine($"В группу {groupName} пытаются добавить человека, хотя в ней уже достигнуто {maxCapacity} людей");
        }

        public void LogBirthDateChangeSuccess(string personName, DateTime newDate)
        {
            Console.WriteLine($"Успешно установлена дата рождения для {personName}: {newDate:dd.MM.yyyy}");
        }

        public void LogBirthDateChangeError(string personName, string errorMessage)
        {
            Console.WriteLine($"Ошибка изменения даты рождения для {personName}: {errorMessage}");
        }
    }
}

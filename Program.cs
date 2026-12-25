using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace колок_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Lesson les1 = new Lesson();
            Lesson les2 = new Lesson();
            Lesson les3 = new Lesson();
            Lesson lesMat = new Lesson("Матан", 1, 0, WeekDays.Monday, "11");
            Lesson lesAlg = new Lesson("Алгебра", 2, 1, WeekDays.Monday, "11");
            Lesson lesAlgPract = new Lesson("Алгебра", 2, 1, WeekDays.Monday, "21");
            Schedule schedule = new Schedule("ФМиКН");

            schedule.Add(les3);
            schedule.Add(les2);
            schedule.Add(les1);
            schedule.Add(lesAlg);   
            schedule.Add(lesAlgPract);
            schedule.Add(lesMat);
            Console.WriteLine(schedule);
            Console.WriteLine();
            schedule.Sort();
            Console.WriteLine(schedule);
            Console.ReadKey();
        }
    }
}

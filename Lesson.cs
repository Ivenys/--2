using System;
using System.Collections.Generic;
using колок_2;

namespace колок_2
{
    public class Lesson : IComparable<Lesson>
    {
        public string Label;
        public int Number;
        public int WeekNumber;
        public WeekDays WeekDay;
        public string GroupNumber;

        private static int counter = 0;
        private static Random rnd = new Random();
        private static List<Lesson> generated = new List<Lesson>();

        public Lesson()
        {
            Label = ((char)('A' + counter)).ToString();
            counter++;

            int number, weekNumber, weekDay, groupIndex;
            string group;
            bool same;

            do
            {
                number = rnd.Next(1, 7);
                weekNumber = rnd.Next(0, 3);
                weekDay = rnd.Next(0, 7);
                groupIndex = rnd.Next(0, 3);
                if (groupIndex == 0)
                {
                    group = "11";
                }
                else if (groupIndex == 1)
                {
                    group = "12";
                }
                else
                {
                    group = "13";
                }

                same = false;
                for (int i = 0; i < generated.Count; i++)
                {
                    Lesson l = generated[i];
                    if (l.Number == number && l.WeekNumber == weekNumber && (int) l.WeekDay == weekDay && l.GroupNumber == group)
                    {
                        same = true;
                        break;
                    }
                }
            }
            while (same);

            Number = number;
            WeekNumber = weekNumber;
            WeekDay = (WeekDays)weekDay;
            GroupNumber = group;

            Lesson copy = new Lesson(Label, Number, WeekNumber, WeekDay, GroupNumber);
            generated.Add(copy);
        }

        public Lesson(string label, int number, int weekNumber, WeekDays weekDay, string groupNumber)
        {
            Label = label;
            Number = number;
            WeekNumber = weekNumber;
            WeekDay = weekDay;
            GroupNumber = groupNumber;
        }

        private string GetDayName()
        {
            if (WeekDay == WeekDays.Monday)
            {
                return "понедельник";
            }
            if (WeekDay == WeekDays.Tuesday)
            {
                return "вторник";
            }
            if (WeekDay == WeekDays.Wednesday)
            {
                return "среда";
            }
            if (WeekDay == WeekDays.Thursday)
            {
                return "четверг";
            }
            if (WeekDay == WeekDays.Friday)
            {
                return "пятница";
            }
            if (WeekDay == WeekDays.Saturday)
            {
                return "суббота";
            }
            return "воскресенье";
        }

        private string GetWeekName()
        {
            if (WeekNumber == 0)
            {
                return "каждую неделю";
            }
            if (WeekNumber == 1)
            {
                return "первая неделя";
            }
            return "вторая неделя";
        }

        public override string ToString()
        {
            return Label + ", " + Number + " пара " + GetDayName() + ", " + GroupNumber + " группа, " + GetWeekName();
        }

        public int CompareTo(Lesson other)
        {
            if (other == null)
            {
                return 1;
            }

            int result = string.Compare(GroupNumber, other.GroupNumber, StringComparison.Ordinal);
            if (result != 0)
            {
                return result;
            }

            result = WeekDay.CompareTo(other.WeekDay);
            if (result != 0)
            {
                return result;
            }

            result = Number.CompareTo(other.Number);
            if (result != 0)
            {
                return result;
            }

            return WeekNumber.CompareTo(other.WeekNumber);
        }
    }
}
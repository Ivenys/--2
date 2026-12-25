using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace колок_2
{
    public class Schedule
    {
        public string Name { get; set; }
        public List<Lesson> listLesson { get; set; }

        public Schedule(string name)
        {
            Name = name;
            listLesson = new List<Lesson>();
        }

        public void Add(Lesson lesson)
        {
            listLesson.Add(lesson);
        }

        public void Sort()
        {
            listLesson.Sort();
        }

        public override string ToString()
        {
            var StringBuilder = new StringBuilder();
            for (int i = 0; i < listLesson.Count; i++)
            {
                StringBuilder.Append($"{i + 1}. {listLesson[i]}");
                if (i < listLesson.Count - 1)
                    StringBuilder.AppendLine().AppendLine();
            }
            return StringBuilder.ToString();
        }
    }
}

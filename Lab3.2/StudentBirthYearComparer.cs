using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab3._2
{
     public class StudentBirthYearComparer : IComparer<Student>
    {
        public int Compare(Student x, Student y)
        {
            return x.BirthYear.CompareTo(y.BirthYear);
        }
    }
}

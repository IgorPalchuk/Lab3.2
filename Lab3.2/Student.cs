using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab3._2
{
    public class Student : IComparable<Student>
    {
        public string TicketNumber { get; set; }
        public string FullName { get; set; }
        public int BirthYear { get; set; }
        public string GroupNumber { get; set; }
        public int Course { get; private set; }

        public Student(string ticketNumber, string fullName, int birthYear, string groupNumber, int course = 1)
        {
            TicketNumber = ticketNumber;
            FullName = fullName;
            BirthYear = birthYear;
            GroupNumber = groupNumber;
            Course = course;
        }

        public void AdvanceToNextCourse()
        {
            Course++;
            Console.WriteLine($"Студента {FullName} переведено на {Course} курс.");
        }

        public int CalculateAge()
        {
            return DateTime.Now.Year - BirthYear;
        }

        public override string ToString()
        {
            return $"Студент: {FullName} (Квиток: {TicketNumber}), " +
                   $"Група: {GroupNumber}, Курс: {Course}, Вік: {CalculateAge()}";
        }

        public int CompareTo(Student other)
        {
            if (other == null) return 1;

            return this.FullName.CompareTo(other.FullName);
        }
    }
}

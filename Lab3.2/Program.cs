using System.Collections;

namespace Lab3._2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Лабораторна робота 3.2. Варіант 1: Студент\n");

            Student s1 = new Student("T1001", "Петренко Петро Петрович", 2005, "IT-11", 2);
            Student s2 = new Student("T1002", "Іваненко Іван Іванович", 2006, "KN-12", 1);
            Student s3 = new Student("T1003", "Сидоренко Сидір Сидорович", 2004, "IT-11", 3);

            Console.WriteLine("--- Демонстрація методів класу Student ---");
            Console.WriteLine(s1.ToString());
            Console.WriteLine($"Вік студента {s1.FullName}: {s1.CalculateAge()} років");
            s1.AdvanceToNextCourse();
            Console.WriteLine($"Оновлена інформація: {s1}\n");


            Console.WriteLine("========== ЗАВДАННЯ 2: КОЛЕКЦІЇ ТА МАСИВИ ==========");

            Console.WriteLine("\n--- 1. Масив (Student[]) ---");
            Student[] studentArray = new Student[3];
            studentArray[0] = s1;
            studentArray[1] = s2;
            studentArray[2] = s3;

            Console.WriteLine("Прохід по масиву:");
            foreach (Student s in studentArray)
            {
                Console.WriteLine(s);
            }

            Student foundStudentArray = Array.Find(studentArray, s => s.TicketNumber == "T1002");
            Console.WriteLine($"Пошук T1002: {foundStudentArray?.FullName ?? "Не знайдено"}");

            studentArray[0].GroupNumber = "IT-21";
            Console.WriteLine($"Оновлення s1: {studentArray[0]}");

            studentArray[1] = null;
            Console.WriteLine("Видалення s2 (встановлено null)");


            Console.WriteLine("\n--- 2. Неузагальнена колекція (ArrayList) ---");
            ArrayList arrayList = new ArrayList();
            arrayList.Add(s1);
            arrayList.Add(s2);
            arrayList.Add(s3);

            Console.WriteLine("Прохід по ArrayList:");
            foreach (object obj in arrayList)
            {
                Student s = (Student)obj;
                Console.WriteLine(s);
            }

            Student foundStudentArrayList = null;
            foreach (object obj in arrayList)
            {
                if (((Student)obj).TicketNumber == "T1002")
                {
                    foundStudentArrayList = (Student)obj;
                    break;
                }
            }
            Console.WriteLine($"Пошук T1002: {foundStudentArrayList?.FullName ?? "Не знайдено"}");

            ((Student)arrayList[2]).AdvanceToNextCourse();
            Console.WriteLine($"Оновлення s3: {arrayList[2]}");

            arrayList.Remove(s2);
            Console.WriteLine("Видалення s2. Залишилось елементів: " + arrayList.Count);


            Console.WriteLine("\n--- 3. Узагальнена колекція (List<Student>) ---");
            List<Student> studentList = new List<Student>();
            studentList.Add(s1);
            studentList.Add(s2);
            studentList.Add(s3);

            Console.WriteLine("Прохід по List<Student>:");
            foreach (Student s in studentList)
            {
                Console.WriteLine(s);
            }

            Student foundStudentList = studentList.Find(s => s.TicketNumber == "T1002");
            Console.WriteLine($"Пошук T1002: {foundStudentList?.FullName ?? "Не знайдено"}");

            studentList[0].GroupNumber = "IT-31";
            Console.WriteLine($"Оновлення s1: {studentList[0]}");

            studentList.Remove(s2);
            Console.WriteLine("Видалення s2. Залишилось елементів: " + studentList.Count);

            Console.WriteLine("\n--- Порівняння поведінки (Завдання 2) ---");
            Console.WriteLine("1. Масив (Student[]): Фіксований розмір. 'Видалення' незручне. Швидкий доступ за індексом. Типізований.");
            Console.WriteLine("2. ArrayList: Динамічний розмір. Зберігає 'object'. НЕ типізований. Потребує 'боксінгу' і 'анбоксінгу'. Потрібне явне приведення типів. Вважається застарілим.");
            Console.WriteLine("3. List<T> (List<Student>): Динамічний розмір. Типізований (безпечний). Немає боксінгу/анбоксінгу. Найкращий варіант.");


            Console.WriteLine("\n========== ЗАВДАННЯ 4: СОРТУВАННЯ ТА ІТЕРАТОР ==========");
            Console.WriteLine("\n--- Демонстрація сортування (List<T>) ---");

            studentList.Add(new Student("T1004", "Авраменко Адам Адамович", 2007, "FI-11", 1));

            Console.WriteLine("\nСписок *до* сортування:");
            foreach (var s in studentList) Console.WriteLine(s);

            studentList.Sort();
            Console.WriteLine("\nСписок *після* сортування (за ПІБ, IComparable<T>):");
            foreach (var s in studentList) Console.WriteLine(s);

            studentList.Sort(new StudentBirthYearComparer());
            Console.WriteLine("\nСписок *після* сортування (за роком народження, IComparer<T>):");
            foreach (var s in studentList) Console.WriteLine(s);


            Console.WriteLine("\n--- Демонстрація Бінарного Дерева (Завдання 3) ---");

            BinaryTree<Student> studentTree = new BinaryTree<Student>();

            studentTree.Add(s1);
            studentTree.Add(s2);
            studentTree.Add(s3);
            studentTree.Add(new Student("T1004", "Авраменко Адам Адамович", 2007, "FI-11", 1));

            Console.WriteLine("\n--- Демонстрація Ітератора (Завдання 4) ---");
            Console.WriteLine("Обхід дерева у ПРЯМОМУ ПОРЯДКУ (Preorder) за допомогою 'foreach':");
            foreach (Student s in studentTree)
            {
                Console.WriteLine(s);
            }

        }
    }
}

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Lab11
{
    public class CollectionService
    {
        private HashtableTask table = new HashtableTask();
        private Journal journal;
        private Random rnd = new Random();
        private int nextNumber = 1;

        public CollectionService(Journal journal)
        {
            this.journal = journal;
        }

        public int Count
        {
            get { return table.Count; }
        }

        public List<KeyValuePair<string, Person>> GetAll()
        {
            return table.GetAll();
        }

        public void Generate(int count)
        {
            string[] surnames = { "Иванов", "Петров", "Сидоров", "Кузнецов", "Смирнов", "Орлов" };
            string[] firstNames = { "Иван", "Петр", "Алексей", "Дмитрий", "Сергей", "Олег" };
            string[] departments = { "ИТ", "Мат", "Физ" };
            string[] positions = { "Ассистент", "Доцент", "Профессор" };

            for (int i = 0; i < count; i++)
            {
                string surname = surnames[rnd.Next(surnames.Length)];
                string name = surname + " " + firstNames[rnd.Next(firstNames.Length)];
                string key = surname + nextNumber;
                nextNumber++;
                string department = departments[rnd.Next(departments.Length)];

                Person person;
                int type = rnd.Next(3);
                if (type == 0)
                {
                    Student s = new Student(name, 18 + rnd.Next(7), 1 + rnd.Next(5), Math.Round(3.0 + rnd.NextDouble() * 2.0, 1));
                    s.Department = department;
                    person = s;
                }
                else if (type == 1)
                {
                    person = new Teacher(name, 30 + rnd.Next(35), department, positions[rnd.Next(positions.Length)]);
                }
                else
                {
                    person = new Employee(name, 22 + rnd.Next(40), rnd.Next(30));
                }
                table.Add(key, person);
            }
            journal.Write("Автозаполнение, элементов: " + count);
        }

        public bool Add(string key, Person person)
        {
            bool ok = table.Add(key, person);
            if (ok) journal.Write("Добавлен элемент с ключом " + key);
            return ok;
        }

        public bool Remove(string key)
        {
            bool ok = table.Remove(key);
            if (ok) journal.Write("Удалён элемент с ключом " + key);
            return ok;
        }

        public bool Edit(string key, Person person)
        {
            if (table.Find(key) == null) return false;
            table.Add(key, person);
            journal.Write("Изменён элемент с ключом " + key);
            return true;
        }

        public Person Find(string key)
        {
            Person person = table.Find(key);
            if (person != null)
                journal.Write("Поиск по ключу " + key + ": найден");
            else
                journal.Write("Поиск по ключу " + key + ": не найден");
            return person;
        }

        public List<KeyValuePair<string, Person>> Sorted(int field)
        {
            List<KeyValuePair<string, Person>> result;
            if (field == 1)
                result = GetAll().OrderBy(p => p.Value.Name).ToList();
            else if (field == 2)
                result = GetAll().OrderBy(p => p.Value.Age).ToList();
            else
                result = GetAll().OrderBy(p => p.Key).ToList();
            journal.Write("Сортировка по полю " + field);
            return result;
        }

        private bool IsType(Person person, int type)
        {
            if (type == 1) return person is Student;
            if (type == 2) return person is Teacher;
            if (type == 3) return person is Employee;
            return person.GetType() == typeof(Person);
        }

        public List<KeyValuePair<string, Person>> Filter(int type, string text)
        {
            List<KeyValuePair<string, Person>> result =
                GetAll().Where(p => IsType(p.Value, type) && p.Value.Name.Contains(text)).ToList();
            journal.Write("Фильтрация, тип " + type + ", имя содержит \"" + text + "\"");
            return result;
        }

        public List<string> RunQueries(double minGrade)
        {
            List<string> lines = new List<string>();
            List<Person> all = GetAll().Select(p => p.Value).ToList();
            List<Student> students = all.OfType<Student>().ToList();

            lines.Add("Количество студентов: " + students.Count);

            if (students.Count > 0)
                lines.Add("Средний балл студентов: " + students.Average(s => s.AverageGrade).ToString("F2"));
            else
                lines.Add("Средний балл студентов: студентов нет");

            if (all.Count > 0)
                lines.Add("Минимальный возраст: " + all.Min(p => p.Age));
            else
                lines.Add("Минимальный возраст: коллекция пуста");

            lines.Add("Студенты с баллом выше " + minGrade + ":");
            List<Student> good = students.Where(s => s.AverageGrade > minGrade).ToList();
            foreach (Student s in good)
                lines.Add("  " + s.Name + ", балл " + s.AverageGrade.ToString("F1"));
            if (good.Count == 0)
                lines.Add("  нет таких студентов");

            journal.Write("Выполнены запросы");
            return lines;
        }

        public void SaveReport(List<string> lines, string fileName)
        {
            List<string> text = new List<string>();
            text.Add("Отчет от " + DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss"));
            text.AddRange(lines);
            text.Add("");
            File.AppendAllLines(fileName, text);
            journal.Write("Результаты запросов сохранены в отчет " + fileName);
        }

        public void Save(string path, string format)
        {
            List<PersonData> list = new List<PersonData>();
            foreach (KeyValuePair<string, Person> pair in GetAll())
                list.Add(PersonData.FromPerson(pair.Key, pair.Value));
            Storage.Save(path, list, format);
            journal.Write("Коллекция сохранена в файл " + path + " (" + format + ")");
        }

        public string Load(string path, string format)
        {
            try
            {
                List<PersonData> list = Storage.Load(path, format);
                if (list == null || list.Count == 0)
                    return "Файл не содержит информации об объектах";

                HashtableTask newTable = new HashtableTask();
                foreach (PersonData data in list)
                    newTable.Add(data.Key, data.ToPerson());

                table = newTable;
                journal.Write("Коллекция загружена из файла " + path + " (" + format + ")");
                return null;
            }
            catch (Exception ex)
            {
                return "Ошибка чтения файла: " + ex.Message;
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace Lab11
{
    class Program
    {
        static string journalFile = "journal.txt";
        static string reportFile = "report.txt";
        static CollectionService service;

        [STAThread]//Т.к. консоль это MTA режим работы потока, а любой UI это STA нужно предписание атрибута, чтоб все работало в одном потоке по очереди
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;
            service = new CollectionService(new Journal(journalFile));

            bool work = true;
            while (work)
            {
                ShowMenu();
                int choice = ReadInt("Выберите пункт: ");
                Console.WriteLine();
                switch (choice)
                {
                    case 1: Generate(); break;
                    case 2: ShowAll(); break;
                    case 3: AddElement(); break;
                    case 4: RemoveElement(); break;
                    case 5: EditElement(); break;
                    case 6: FindElement(); break;
                    case 7: SortElements(); break;
                    case 8: FilterElements(); break;
                    case 9: RunQueries(); break;
                    case 10: SaveCollection(); break;
                    case 11: LoadCollection(); break;
                    case 12: ShowTextFile(journalFile); break;
                    case 13: ShowTextFile(reportFile); break;
                    case 0: work = false; break;
                    default: Console.WriteLine("Нет такого пункта"); break;
                }
            }
        }

        static void ShowMenu()
        {
            Console.WriteLine();
            Console.WriteLine("1. Автозаполнение коллекции");
            Console.WriteLine("2. Просмотр коллекции");
            Console.WriteLine("3. Добавить элемент");
            Console.WriteLine("4. Удалить элемент по ключу");
            Console.WriteLine("5. Изменить элемент по ключу");
            Console.WriteLine("6. Найти элемент по ключу");
            Console.WriteLine("7. Сортировка");
            Console.WriteLine("8. Фильтрация");
            Console.WriteLine("9. Запросы (результат в отчет)");
            Console.WriteLine("10. Сохранить коллекцию в файл");
            Console.WriteLine("11. Загрузить коллекцию из файла");
            Console.WriteLine("12. Просмотр журнала");
            Console.WriteLine("13. Просмотр отчета");
            Console.WriteLine("0. Выход");
        }

        static string ReadString(string text)
        {
            Console.Write(text);
            string line = Console.ReadLine();
            if (line == null) return "";
            return line.Trim();
        }

        static int ReadInt(string text)
        {
            int value;
            Console.Write(text);
            while (!int.TryParse(Console.ReadLine(), out value))
                Console.Write("Нужно целое число. Повторите: ");
            return value;
        }

        static double ReadDouble(string text)
        {
            double value;
            Console.Write(text);
            while (!double.TryParse(Console.ReadLine().Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out value))
                Console.Write("Нужно число. Повторите: ");
            return value;
        }

        static int ReadType()
        {
            Console.WriteLine("Тип: 0 - Персона, 1 - Студент, 2 - Преподаватель, 3 - Сотрудник");
            int type = ReadInt("Выберите тип: ");
            while (type < 0 || type > 3)
                type = ReadInt("Нужно число от 0 до 3: ");
            return type;
        }

        static string ReadFormat()
        {
            Console.WriteLine("Формат: 1 - бинарный, 2 - JSON, 3 - XML");
            int format = ReadInt("Выберите формат: ");
            while (format < 1 || format > 3)
                format = ReadInt("Нужно число от 1 до 3: ");
            if (format == 2) return "json";
            if (format == 3) return "xml";
            return "bin";
        }

        static string GetFilter(string format)
        {
            if (format == "json") return "JSON (*.json)|*.json";
            if (format == "xml") return "XML (*.xml)|*.xml";
            return "Бинарный (*.bin)|*.bin";
        }

        static string ChooseSaveFile(string filter, string fileName)
        {
            SaveFileDialog dialog = new SaveFileDialog();
            dialog.Filter = filter;
            dialog.FileName = fileName;
            if (dialog.ShowDialog() == DialogResult.OK)
                return dialog.FileName;
            return null;
        }

        static string ChooseOpenFile(string filter, string fileName)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = filter;
            dialog.FileName = fileName;
            dialog.InitialDirectory = Directory.GetCurrentDirectory();
            if (dialog.ShowDialog() == DialogResult.OK)
                return dialog.FileName;
            return null;
        }

        static Person ReadPerson(int type)
        {
            string name = ReadString("Имя: ");
            int age = ReadInt("Возраст: ");
            if (type == 1)
            {
                int course = ReadInt("Курс: ");
                double grade = ReadDouble("Средний балл: ");
                string department = ReadString("Кафедра: ");
                Student student = new Student(name, age, course, grade);
                student.Department = department;
                return student;
            }
            if (type == 2)
            {
                string department = ReadString("Кафедра: ");
                string position = ReadString("Должность: ");
                return new Teacher(name, age, department, position);
            }
            if (type == 3)
            {
                int experience = ReadInt("Стаж: ");
                return new Employee(name, age, experience);
            }
            return new Person(name, age);
        }

        static int GetTypeNumber(Person person)
        {
            if (person is Student) return 1;
            if (person is Teacher) return 2;
            if (person is Employee) return 3;
            return 0;
        }

        static void PrintList(List<KeyValuePair<string, Person>> list)
        {
            if (list.Count == 0)
            {
                Console.WriteLine("Ничего не найдено");
                return;
            }
            foreach (KeyValuePair<string, Person> pair in list)
            {
                Console.Write("[" + pair.Key + "] ");
                pair.Value.Show();
            }
        }

        static void Generate()
        {
            int count = ReadInt("Сколько элементов создать: ");
            if (count <= 0)
            {
                Console.WriteLine("Количество должно быть больше нуля");
                return;
            }
            service.Generate(count);
            Console.WriteLine("Коллекция заполнена");
        }

        static void ShowAll()
        {
            if (service.Count == 0)
            {
                Console.WriteLine("Коллекция пуста");
                return;
            }
            PrintList(service.GetAll());
        }

        static void AddElement()
        {
            string key = ReadString("Ключ: ");
            if (key == "")
            {
                Console.WriteLine("Ключ не может быть пустым");
                return;
            }
            int type = ReadType();
            Person person = ReadPerson(type);
            if (service.Add(key, person))
                Console.WriteLine("Элемент добавлен");
            else
                Console.WriteLine("Не удалось добавить элемент");
        }

        static void RemoveElement()
        {
            string key = ReadString("Ключ: ");
            if (service.Remove(key))
                Console.WriteLine("Элемент удален");
            else
                Console.WriteLine("Элемент с таким ключом не найден");
        }

        static void EditElement()
        {
            string key = ReadString("Ключ: ");
            Person old = service.Find(key);
            if (old == null)
            {
                Console.WriteLine("Элемент с таким ключом не найден");
                return;
            }
            Console.WriteLine("Сейчас:");
            old.Show();
            Console.WriteLine("Введите новые значения:");
            Person person = ReadPerson(GetTypeNumber(old));
            service.Edit(key, person);
            Console.WriteLine("Элемент изменен");
        }

        static void FindElement()
        {
            string key = ReadString("Ключ: ");
            Person person = service.Find(key);
            if (person == null)
                Console.WriteLine("Элемент с таким ключом не найден");
            else
                person.Show();
        }

        static void SortElements()
        {
            if (service.Count == 0)
            {
                Console.WriteLine("Коллекция пуста");
                return;
            }
            Console.WriteLine("Поле: 1 - имя, 2 - возраст, 3 - ключ");
            int field = ReadInt("Выберите поле: ");
            PrintList(service.Sorted(field));
        }

        static void FilterElements()
        {
            if (service.Count == 0)
            {
                Console.WriteLine("Коллекция пуста");
                return;
            }
            int type = ReadType();
            string text = ReadString("Имя содержит (можно пусто): ");
            PrintList(service.Filter(type, text));
        }

        static void RunQueries()
        {
            double minGrade = ReadDouble("Минимальный балл для запроса: ");
            List<string> lines = service.RunQueries(minGrade);
            foreach (string line in lines)
                Console.WriteLine(line);
            service.SaveReport(lines, reportFile);
            Console.WriteLine("Результаты сохранены в " + reportFile);
        }

        static void SaveCollection()
        {
            if (service.Count == 0)
            {
                Console.WriteLine("Коллекция пуста, сохранять нечего");
                return;
            }
            string format = ReadFormat();
            string path = ChooseSaveFile(GetFilter(format), "collection");
            if (path == null)
            {
                Console.WriteLine("Сохранение отменено");
                return;
            }
            try
            {
                service.Save(path, format);
                Console.WriteLine("Коллекция сохранена");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка записи файла: " + ex.Message);
            }
        }

        static void LoadCollection()
        {
            string format = ReadFormat();
            string path = ChooseOpenFile(GetFilter(format), "");
            if (path == null)
            {
                Console.WriteLine("Загрузка отменена");
                return;
            }
            string error = service.Load(path, format);
            if (error == null)
                Console.WriteLine("Коллекция загружена, элементов: " + service.Count);
            else
                Console.WriteLine(error);
        }

        static void ShowTextFile(string defaultName)
        {
            string path = ChooseOpenFile("Текстовые файлы (*.txt)|*.txt", defaultName);
            if (path == null)
            {
                Console.WriteLine("Отменено");
                return;
            }
            try
            {
                string[] lines = File.ReadAllLines(path);
                if (lines.Length == 0)
                    Console.WriteLine("Файл пуст");
                foreach (string line in lines)
                    Console.WriteLine(line);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка чтения файла: " + ex.Message);
            }
        }
    }
}

using System;

namespace Lab16
{
    public class PersonData
    {
        public string Key { get; set; } = "";
        public string Type { get; set; } = "";
        public string Name { get; set; } = "";
        public int Age { get; set; }
        public int Course { get; set; }
        public double AverageGrade { get; set; }
        public string Department { get; set; } = "";
        public string Position { get; set; } = "";
        public int Experience { get; set; }

        public static PersonData FromPerson(string key, Person person)
        {
            PersonData data = new PersonData();
            data.Key = key;
            data.Name = person.Name;
            data.Age = person.Age;
            if (person is Student)
            {
                Student s = (Student)person;
                data.Type = "Student";
                data.Course = s.Course;
                data.AverageGrade = s.AverageGrade;
                data.Department = s.Department;
            }
            else if (person is Teacher)
            {
                Teacher t = (Teacher)person;
                data.Type = "Teacher";
                data.Department = t.Department;
                data.Position = t.Position;
            }
            else if (person is Employee)
            {
                Employee e = (Employee)person;
                data.Type = "Employee";
                data.Experience = e.Experience;
            }
            else
            {
                data.Type = "Person";
            }
            return data;
        }

        public Person ToPerson()
        {
            if (Type == "Student")
            {
                Student s = new Student(Name, Age, Course, AverageGrade);
                s.Department = Department;
                return s;
            }
            if (Type == "Teacher")
                return new Teacher(Name, Age, Department, Position);
            if (Type == "Employee")
                return new Employee(Name, Age, Experience);
            if (Type == "Person")
                return new Person(Name, Age);
            throw new Exception("Неизвестный тип объекта: " + Type);
        }
    }
}

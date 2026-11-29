using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Xml.Serialization;

namespace Lab11
{
    public static class Storage
    {
        public static void Save(string path, List<PersonData> list, string format)
        {
            if (format == "json")
                SaveJson(path, list);
            else if (format == "xml")
                SaveXml(path, list);
            else
                SaveBinary(path, list);
        }

        public static List<PersonData> Load(string path, string format)
        {
            if (format == "json")
                return LoadJson(path);
            if (format == "xml")
                return LoadXml(path);
            return LoadBinary(path);
        }

        private static void SaveBinary(string path, List<PersonData> list)
        {
            using (BinaryWriter writer = new BinaryWriter(File.Open(path, FileMode.Create)))
            {
                writer.Write(list.Count);
                foreach (PersonData d in list)
                {
                    writer.Write(d.Key);
                    writer.Write(d.Type);
                    writer.Write(d.Name);
                    writer.Write(d.Age);
                    writer.Write(d.Course);
                    writer.Write(d.AverageGrade);
                    writer.Write(d.Department);
                    writer.Write(d.Position);
                    writer.Write(d.Experience);
                }
            }
        }

        private static List<PersonData> LoadBinary(string path)
        {
            List<PersonData> list = new List<PersonData>();
            using (BinaryReader reader = new BinaryReader(File.Open(path, FileMode.Open)))
            {
                int count = reader.ReadInt32();
                if (count < 0 || count > 1000000)
                    throw new Exception("Неверный формат файла");
                for (int i = 0; i < count; i++)
                {
                    PersonData d = new PersonData();
                    d.Key = reader.ReadString();
                    d.Type = reader.ReadString();
                    d.Name = reader.ReadString();
                    d.Age = reader.ReadInt32();
                    d.Course = reader.ReadInt32();
                    d.AverageGrade = reader.ReadDouble();
                    d.Department = reader.ReadString();
                    d.Position = reader.ReadString();
                    d.Experience = reader.ReadInt32();
                    list.Add(d);
                }
            }
            return list;
        }

        private static void SaveJson(string path, List<PersonData> list)
        {
            JsonSerializerOptions options = new JsonSerializerOptions();
            options.WriteIndented = true;
            options.Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping;
            string text = JsonSerializer.Serialize(list, options);
            File.WriteAllText(path, text);
        }

        private static List<PersonData> LoadJson(string path)
        {
            string text = File.ReadAllText(path);
            return JsonSerializer.Deserialize<List<PersonData>>(text);
        }

        private static void SaveXml(string path, List<PersonData> list)
        {
            XmlSerializer serializer = new XmlSerializer(typeof(List<PersonData>));
            using (FileStream stream = new FileStream(path, FileMode.Create))
            {
                serializer.Serialize(stream, list);
            }
        }

        private static List<PersonData> LoadXml(string path)
        {
            XmlSerializer serializer = new XmlSerializer(typeof(List<PersonData>));
            using (FileStream stream = new FileStream(path, FileMode.Open))
            {
                return (List<PersonData>)serializer.Deserialize(stream);
            }
        }
    }
}

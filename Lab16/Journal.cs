using System;
using System.IO;

namespace Lab16
{
    public class Journal
    {
        public string FileName { get; private set; }

        public Journal(string fileName)
        {
            FileName = fileName;
        }

        public void Write(string operation)
        {
            string line = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss") + " " + operation;
            File.AppendAllText(FileName, line + Environment.NewLine);
        }
    }
}

using System;
using System.Collections.Generic;

namespace Lab16
{
    public class HashtableTask
    {
        private Entry[] table;
        private int size;
        private int count;

        public double LoadFactor
        {
            get { return (double)count / size; }
        }

        public int Count
        {
            get { return count; }
        }

        public int Size
        {
            get { return size; }
        }

        public HashtableTask(int size = 11)
        {
            if (size < 2) size = 2;
            this.size = size;
            table = new Entry[size];
            count = 0;
        }

        private int Hash(string key)
        {
            int code = 0;
            foreach (char c in key) code += (int)c;
            return Math.Abs(code) % size;
        }

        public bool Add(string key, Person person)
        {
            if (string.IsNullOrEmpty(key) || person == null)
                return false;
            if ((double)count / size >= 0.7)
                Rehash();

            int index = Hash(key);
            int firstDeleted = -1;
            for (int i = 0; i < size; i++)
            {
                int cur = (index + i) % size;
                if (table[cur].IsOccupied && table[cur].Key == key)
                {
                    table[cur].Value = person;
                    return true;
                }
                if (table[cur].IsDeleted && firstDeleted == -1)
                    firstDeleted = cur;
                if (!table[cur].IsOccupied && !table[cur].IsDeleted)
                {
                    int insertAt = cur;
                    if (firstDeleted != -1) insertAt = firstDeleted;
                    Put(insertAt, key, person);
                    return true;
                }
            }
            if (firstDeleted != -1)
            {
                Put(firstDeleted, key, person);
                return true;
            }
            return false;
        }

        private void Put(int index, string key, Person person)
        {
            table[index].Key = key;
            table[index].Value = person;
            table[index].IsOccupied = true;
            table[index].IsDeleted = false;
            count++;
        }

        public Person Find(string key)
        {
            if (string.IsNullOrEmpty(key)) return null;
            int index = Hash(key);
            for (int i = 0; i < size; i++)
            {
                int cur = (index + i) % size;
                if (!table[cur].IsOccupied && !table[cur].IsDeleted)
                    return null;
                if (table[cur].IsOccupied && table[cur].Key == key)
                    return table[cur].Value;
            }
            return null;
        }

        public bool Remove(string key)
        {
            if (string.IsNullOrEmpty(key)) return false;
            int index = Hash(key);
            for (int i = 0; i < size; i++)
            {
                int cur = (index + i) % size;
                if (!table[cur].IsOccupied && !table[cur].IsDeleted)
                    return false;
                if (table[cur].IsOccupied && table[cur].Key == key)
                {
                    table[cur].IsOccupied = false;
                    table[cur].IsDeleted = true;
                    table[cur].Key = null;
                    table[cur].Value = null;
                    count--;
                    return true;
                }
            }
            return false;
        }

        public List<KeyValuePair<string, Person>> GetAll()
        {
            List<KeyValuePair<string, Person>> result = new List<KeyValuePair<string, Person>>();
            foreach (Entry e in table)
            {
                if (e.IsOccupied)
                    result.Add(new KeyValuePair<string, Person>(e.Key, e.Value));
            }
            return result;
        }

        private void Rehash()
        {
            Entry[] oldTable = table;
            int newSize = size * 2 + 1;
            while (!IsPrime(newSize))
                newSize++;
            size = newSize;
            table = new Entry[size];
            count = 0;
            foreach (Entry e in oldTable)
            {
                if (e.IsOccupied)
                    Add(e.Key, e.Value);
            }
        }

        private bool IsPrime(int number)
        {
            if (number < 2) return false;
            for (int i = 2; i * i <= number; i++)
            {
                if (number % i == 0) return false;
            }
            return true;
        }

        public void Print()
        {
            Console.WriteLine($"Хеш-таблица (размер {size}, элементов {count}, заполнение {Math.Round(LoadFactor * 100, 0)}%):");
            for (int i = 0; i < size; i++)
            {
                Console.Write($"[{i,2}] ");
                if (table[i].IsOccupied)
                    Console.WriteLine($"\"{table[i].Key}\" -> {table[i].Value.Name}");
                else if (table[i].IsDeleted)
                    Console.WriteLine("<удалено>");
                else
                    Console.WriteLine("—");
            }
        }
    }
}

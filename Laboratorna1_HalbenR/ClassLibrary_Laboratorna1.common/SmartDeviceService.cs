using ClassLibrary_Laboratorna1.common;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace ClassLibrary_Laboratorna1.Common
{
    public class SmartDeviceService<T> : ICrudService<T> where T : SmartDevice
    {
        private List<T> _items = new List<T>();

        public void Create(T element) => _items.Add(element);

        public T? Read(Guid id) => _items.FirstOrDefault(x => x.Id == id);

        public IEnumerable<T> ReadAll() => _items;

        public void Update(T element)
        {
            var index = _items.FindIndex(x => x.Id == element.Id);
            if (index != -1) _items[index] = element;
        }

        public void Remove(T element) => _items.Remove(element);
        public void Save(string filePath)
        {
            var json = JsonSerializer.Serialize(_items);
            File.WriteAllText(filePath, json);
            Console.WriteLine($"Дані збережено у файл: {filePath}");
        }

        public void Load(string filePath)
        {
            if (File.Exists(filePath))
            {
                var json = File.ReadAllText(filePath);
                _items = JsonSerializer.Deserialize<List<T>>(json) ?? new List<T>();
                Console.WriteLine("Дані успішно завантажено.");
            }
        }
    }
}
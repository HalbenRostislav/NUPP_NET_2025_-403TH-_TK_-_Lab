using ClassLibrary_Laboratorna1.common;
using ClassLibrary_Laboratorna1.Common;
using System;

namespace ClassLibrary_Laboratorna1.ConsoleApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            var service = new SmartDeviceService<SmartDevice>();
            var lamp = new SmartLight("Кухонна лампа", "LED");
            var thermo = new SmartThermostat("Основний термостат");
            lamp.StatusChanged += (msg) => Console.WriteLine($"[ПОДІЯ]: {msg}");
            service.Create(lamp);
            service.Create(thermo);

            Console.WriteLine("--- Список пристроїв ---");
            foreach (var device in service.ReadAll())
            {
                device.PrintShortInfo();
            }
            lamp.TurnOn();

            service.Save("devices.json");

            Console.WriteLine("\nРоботу завершено. Натисніть будь-яку клавішу...");
            Console.ReadKey();
        }
    }
}
using System;

namespace ClassLibrary_Laboratorna1.common
{
    public delegate void DeviceStatusHandler(string message);

    public class SmartDevice
    {
        public static int TotalDevicesCount = 0;
        public Guid Id { get; set; }
        public string Name { get; set; }
        public bool IsEnabled { get; set; }
        public event DeviceStatusHandler StatusChanged;
        static SmartDevice()
        {
            TotalDevicesCount = 0;
        }
        public SmartDevice(string name)
        {
            Id = Guid.NewGuid();
            Name = name;
            IsEnabled = false;
            TotalDevicesCount++;
        }
        public virtual void TurnOn()
        {
            IsEnabled = true;
            StatusChanged?.Invoke($"{Name} було увімкнено.");
        }
        public static void DisplayBrandInfo()
        {
            Console.WriteLine("HalbenSmart - найкращі пристрої для дому.");
        }
    }
}
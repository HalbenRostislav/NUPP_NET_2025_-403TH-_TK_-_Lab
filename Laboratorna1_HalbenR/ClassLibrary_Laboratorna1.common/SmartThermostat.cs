using ClassLibrary_Laboratorna1.common;

namespace ClassLibrary_Laboratorna1.common
{
    public class SmartThermostat : SmartDevice
    {
        public double CurrentTemperature { get; set; }
        public double TargetTemperature { get; set; }
        public string Mode { get; set; }

        public SmartThermostat(string name) : base(name)
        {
            CurrentTemperature = 20.0;
            TargetTemperature = 22.5;
            Mode = "Eco";
        }

        public void SetTemperature(double temp)
        {
            TargetTemperature = temp;
            Console.WriteLine($"Цільову температуру встановлено на {TargetTemperature}°C");
        }
    }
}
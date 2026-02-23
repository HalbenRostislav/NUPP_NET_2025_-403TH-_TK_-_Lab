using ClassLibrary_Laboratorna1.common;
using System.Xml.Linq;

namespace ClassLibrary_Laboratorna1.common
{
    public class SmartLight : SmartDevice
    {
        public int Brightness { get; set; }
        public string Color { get; set; }
        public string BulbType { get; set; }

        public SmartLight(string name, string bulbType) : base(name)
        {
            BulbType = bulbType;
            Brightness = 100;
            Color = "White";
        }
        public override void TurnOn()
        {
            base.TurnOn();
            Console.WriteLine($"Лампа {Name} світить кольором {Color}.");
        }
    }
}
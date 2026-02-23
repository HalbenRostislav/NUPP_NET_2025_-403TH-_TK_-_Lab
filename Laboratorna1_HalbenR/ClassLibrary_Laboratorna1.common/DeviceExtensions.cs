namespace ClassLibrary_Laboratorna1.common
{
    public static class DeviceExtensions
    {
        public static void PrintShortInfo(this SmartDevice device)
        {
            Console.WriteLine($"[DEVICE INFO] ID: {device.Id}, Name: {device.Name}, Status: {device.IsEnabled}");
        }
    }
}
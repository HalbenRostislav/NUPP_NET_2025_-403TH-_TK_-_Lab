namespace ClassLibrary_Laboratorna1.common
{
    public class Room
    {
        public Guid Id { get; set; }
        public string RoomName { get; set; }
        public double Area { get; set; }

        public Room(string name, double area)
        {
            Id = Guid.NewGuid();
            RoomName = name;
            Area = area;
        }
    }
}
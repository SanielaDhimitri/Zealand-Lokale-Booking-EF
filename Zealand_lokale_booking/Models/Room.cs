namespace Zealand_lokale_booking.Models
{
    public class Room
    {
        //Properties
        public int RoomId { get; set; }
        public string RoomName { get; set; } = string.Empty;
        public int Capacity { get; set; }
        public int Floor { get; set; }

        public int BuildingId { get; set; }
        public int RoomTypeId { get; set; }
        public int? SmartBoardId { get; set; }


        // Navigation Properties
        public Building? Building { get; set; }

        public RoomType? RoomType { get; set; }

        public SmartBoard? SmartBoard { get; set; }

        public ICollection<Booking> Bookings { get; set; }
            = new List<Booking>();
        public Room()
        {
        }
        //Constructor
        public Room(int roomId, string roomName,
           int capacity, int floor,
           int buildingId, int roomTypeId)
        {
            RoomId = roomId;
            RoomName = roomName;
            Capacity = capacity;
            Floor = floor;
            BuildingId = buildingId;
            RoomTypeId = roomTypeId;
        }
        //metode
        public override string ToString()
        {
            return $"{RoomName} - Kapacitet: {Capacity}";
        }
    }
}


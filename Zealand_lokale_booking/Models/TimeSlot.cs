namespace Zealand_lokale_booking.Models
{
    public class TimeSlot
    {
        public int TimeSlotId { get; set; }
        public string StartTime { get; set; }
        public string EndTime { get; set; }

        public TimeSlot()
        {
        }

        public TimeSlot(int timeSlotId, string startTime, string endTime)
        {
            TimeSlotId = timeSlotId;
            StartTime = startTime;
            EndTime = endTime;
        }

        public override string ToString()
        {
            return $"{StartTime} - {EndTime}";
        }
    }
}

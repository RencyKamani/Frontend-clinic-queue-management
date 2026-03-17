namespace Clinic_Queue_Management.Models
{
    public class QueueEntry
    {
        public int id { get; set; }
        public int tokenNumber { get; set; }
        public string status { get; set; }
    }

    public class QueueUpdateRequest
    {
        public string status { get; set; }
    }
}
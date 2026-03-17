namespace Clinic_Queue_Management.Models
{
    public class DoctorQueue
    {
        public int appointmentId { get; set; }
        public int tokenNumber { get; set; }
        public string patientName { get; set; }
        public string timeSlot { get; set; }
        public string status { get; set; }
    }
}
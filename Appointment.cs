namespace Clinic_Queue_Management.Models
{
    public class Appointment
    {
        public int id { get; set; }
        public string appointmentDate { get; set; }
        public string timeSlot { get; set; }
        public string status { get; set; }
        public int patientId { get; set; }
        public int clinicId { get; set; }
        public string createdAt { get; set; }
        public QueueEntry queueEntry { get; set; }
    }

    public class BookAppointmentRequest
    {
        public string appointmentDate { get; set; }
        public string timeSlot { get; set; }
    }
}
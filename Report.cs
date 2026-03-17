namespace Clinic_Queue_Management.Models
{
    public class AddReportRequest
    {
        public string diagnosis { get; set; }
        public string tests { get; set; }
        public string remarks { get; set; }
    }

    public class Report
    {
        public int id { get; set; }
        public int appointmentId { get; set; }
        public string diagnosis { get; set; }
        public string tests { get; set; }
        public string remarks { get; set; }
    }
}
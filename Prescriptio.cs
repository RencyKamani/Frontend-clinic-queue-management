namespace Clinic_Queue_Management.Models
{
    public class PrescriptionMedicine
    {
        public string name { get; set; }
        public string dosage { get; set; }
    }

    public class AddPrescriptionRequest
    {
        public List<PrescriptionMedicine> medicines { get; set; }
        public string notes { get; set; }
    }

    public class Prescription
    {
        public int id { get; set; }
        public int appointmentId { get; set; }
        public List<PrescriptionMedicine> medicines { get; set; }
        public string notes { get; set; }
    }
}
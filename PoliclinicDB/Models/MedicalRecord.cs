using System;

namespace PolyclinicDB.Models
{
    public class MedicalRecord
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public int DoctorId { get; set; }
        public DateTime VisitDate { get; set; }
        public string Diagnosis { get; set; }
        public string Prescription { get; set; }
        public string Notes { get; set; }

        // Навигационные свойства
        public virtual Patient Patient { get; set; }
        public virtual Doctor Doctor { get; set; }
    }
}
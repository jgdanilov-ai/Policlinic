using System;

namespace PolyclinicDB.Models
{
    public class Appointment
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public int DoctorId { get; set; }
        public DateTime AppointmentDate { get; set; }
        public string Status { get; set; } // "Запланирован", "Завершен", "Отменен"

        public virtual Patient Patient { get; set; }
        public virtual Doctor Doctor { get; set; }
    }
}
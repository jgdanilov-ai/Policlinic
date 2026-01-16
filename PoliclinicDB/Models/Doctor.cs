using System.Collections.Generic;

namespace PolyclinicDB.Models
{
    public class Doctor
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Specialization { get; set; }
        public string RoomNumber { get; set; }
        public string Phone { get; set; }

        // Навигационные свойства
        public virtual ICollection<Appointment> Appointments { get; set; }

        public Doctor()
        {
            Appointments = new List<Appointment>();
        }
    }
}
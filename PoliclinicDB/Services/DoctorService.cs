using PolyclinicDB.Database;
using PolyclinicDB.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace PolyclinicDB.Services
{
    public class DoctorService
    {
        private readonly DatabaseContext _context;

        public DoctorService(DatabaseContext context)
        {
            _context = context;
        }

        // SELECT всех врачей
        public List<Doctor> GetAllDoctors()
        {
            return _context.Doctors.ToList();
        }

        // SELECT врача по ID
        public Doctor GetDoctorById(int id)
        {
            return _context.Doctors.FirstOrDefault(d => d.Id == id);
        }

        // INSERT нового врача
        public void AddDoctor(string fullName, string specialization, string roomNumber)
        {
            var doctor = new Doctor
            {
                FullName = fullName,
                Specialization = specialization,
                RoomNumber = roomNumber
            };

            _context.Doctors.Add(doctor);
            _context.SaveChanges();
            Console.WriteLine($"Врач {fullName} добавлен. ID: {doctor.Id}");
        }

        // UPDATE врача
        public bool UpdateDoctor(int id, string roomNumber)
        {
            var doctor = _context.Doctors.FirstOrDefault(d => d.Id == id);
            if (doctor == null)
                return false;

            doctor.RoomNumber = roomNumber;
            _context.SaveChanges();
            return true;
        }

        // DELETE врача
        public bool DeleteDoctor(int id)
        {
            var doctor = _context.Doctors.FirstOrDefault(d => d.Id == id);
            if (doctor == null)
                return false;

            _context.Doctors.Remove(doctor);
            _context.SaveChanges();
            return true;
        }
    }
}
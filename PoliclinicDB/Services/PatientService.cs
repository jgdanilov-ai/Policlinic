using PolyclinicDB.Database;
using PolyclinicDB.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace PolyclinicDB.Services
{
    public class PatientService
    {
        private readonly DatabaseContext _context;

        public PatientService(DatabaseContext context)
        {
            _context = context;
        }

        // SELECT всех пациентов
        public List<Patient> GetAllPatients()
        {
            return _context.Patients.ToList();
        }

        // SELECT пациента по ID
        public Patient GetPatientById(int id)
        {
            return _context.Patients.FirstOrDefault(p => p.Id == id);
        }

        // INSERT нового пациента
        public void AddPatient(string fullName, DateTime birthDate, string phone, string address)
        {
            var patient = new Patient
            {
                FullName = fullName,
                BirthDate = birthDate,
                Phone = phone,
                Address = address
            };

            _context.Patients.Add(patient);
            _context.SaveChanges();
            Console.WriteLine($"Пациент {fullName} добавлен. ID: {patient.Id}");
        }

        // UPDATE пациента
        public bool UpdatePatient(int id, string phone, string address)
        {
            var patient = _context.Patients.FirstOrDefault(p => p.Id == id);
            if (patient == null)
                return false;

            patient.Phone = phone;
            patient.Address = address;
            _context.SaveChanges();
            return true;
        }

        // DELETE пациента
        public bool DeletePatient(int id)
        {
            var patient = _context.Patients.FirstOrDefault(p => p.Id == id);
            if (patient == null)
                return false;

            _context.Patients.Remove(patient);
            _context.SaveChanges();
            return true;
        }
    }
}
using PolyclinicDB.Database;
using PolyclinicDB.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace PolyclinicDB.Services
{
    public class AppointmentService
    {
        private readonly DatabaseContext _context;

        public AppointmentService(DatabaseContext context)
        {
            _context = context;
        }

        // SELECT всех записей
        public List<Appointment> GetAllAppointments()
        {
            return _context.Appointments
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .ToList();
        }

        // SELECT записей по пациенту
        public List<Appointment> GetAppointmentsByPatient(int patientId)
        {
            return _context.Appointments
                .Include(a => a.Doctor)
                .Where(a => a.PatientId == patientId)
                .ToList();
        }

        // SELECT записей по врачу
        public List<Appointment> GetAppointmentsByDoctor(int doctorId)
        {
            return _context.Appointments
                .Include(a => a.Patient)
                .Where(a => a.DoctorId == doctorId)
                .ToList();
        }

        // INSERT новой записи
        public bool AddAppointment(int patientId, int doctorId, DateTime appointmentDate)
        {
            // Проверяем, существует ли пациент
            var patient = _context.Patients.FirstOrDefault(p => p.Id == patientId);
            if (patient == null)
            {
                Console.WriteLine("Пациент не найден!");
                return false;
            }

            // Проверяем, существует ли врач
            var doctor = _context.Doctors.FirstOrDefault(d => d.Id == doctorId);
            if (doctor == null)
            {
                Console.WriteLine("Врач не найден!");
                return false;
            }

            // Проверяем, свободно ли время у врача
            var isTimeBusy = _context.Appointments
                .Any(a => a.DoctorId == doctorId &&
                         a.AppointmentDate.Date == appointmentDate.Date &&
                         a.AppointmentDate.Hour == appointmentDate.Hour &&
                         a.Status != "Отменен");

            if (isTimeBusy)
            {
                Console.WriteLine("Это время уже занято!");
                return false;
            }

            var appointment = new Appointment
            {
                PatientId = patientId,
                DoctorId = doctorId,
                AppointmentDate = appointmentDate,
                Status = "Запланирован"
            };

            _context.Appointments.Add(appointment);
            _context.SaveChanges();
            Console.WriteLine($"Запись создана! ID: {appointment.Id}");
            return true;
        }

        // UPDATE записи (перенос)
        public bool UpdateAppointment(int appointmentId, DateTime newDate)
        {
            var appointment = _context.Appointments.FirstOrDefault(a => a.Id == appointmentId);
            if (appointment == null)
                return false;

            // Проверяем новое время
            var isTimeBusy = _context.Appointments
                .Any(a => a.DoctorId == appointment.DoctorId &&
                         a.Id != appointmentId &&
                         a.AppointmentDate.Date == newDate.Date &&
                         a.AppointmentDate.Hour == newDate.Hour &&
                         a.Status != "Отменен");

            if (isTimeBusy)
            {
                Console.WriteLine("Новое время уже занято!");
                return false;
            }

            appointment.AppointmentDate = newDate;
            _context.SaveChanges();
            return true;
        }

        // UPDATE статуса записи
        public bool UpdateAppointmentStatus(int appointmentId, string status)
        {
            var appointment = _context.Appointments.FirstOrDefault(a => a.Id == appointmentId);
            if (appointment == null)
                return false;

            appointment.Status = status;
            _context.SaveChanges();
            return true;
        }

        // DELETE записи
        public bool DeleteAppointment(int appointmentId)
        {
            var appointment = _context.Appointments.FirstOrDefault(a => a.Id == appointmentId);
            if (appointment == null)
                return false;

            _context.Appointments.Remove(appointment);
            _context.SaveChanges();
            return true;
        }

        // Получить свободное время врача
        public List<DateTime> GetAvailableTimes(int doctorId, DateTime date)
        {
            var busyTimes = _context.Appointments
                .Where(a => a.DoctorId == doctorId &&
                           a.AppointmentDate.Date == date.Date &&
                           a.Status != "Отменен")
                .Select(a => a.AppointmentDate.Hour)
                .ToList();

            var availableTimes = new List<DateTime>();

            // Рабочие часы: с 9 до 18
            for (int hour = 9; hour < 18; hour++)
            {
                if (!busyTimes.Contains(hour))
                {
                    availableTimes.Add(new DateTime(date.Year, date.Month, date.Day, hour, 0, 0));
                }
            }

            return availableTimes;
        }
    }
}
using PolyclinicDB.Models;
using System;
using System.Linq;

namespace PolyclinicDB.Database
{
    public static class DatabaseInitializer
    {
        public static void Initialize(DatabaseContext context)
        {
            context.Database.EnsureCreated();

            if (context.Patients.Any())
                return;

            // Добавляем врачей
            var doctors = new Doctor[]
            {
                new Doctor { FullName = "Иванов Иван Иванович", Specialization = "Терапевт", RoomNumber = "101" },
                new Doctor { FullName = "Петрова Мария Сергеевна", Specialization = "Хирург", RoomNumber = "102" },
                new Doctor { FullName = "Сидоров Алексей Петрович", Specialization = "Кардиолог", RoomNumber = "201" }
            };

            context.Doctors.AddRange(doctors);
            context.SaveChanges();

            // Добавляем пациентов
            var patients = new Patient[]
            {
                new Patient { FullName = "Смирнов Андрей", BirthDate = new DateTime(1985, 5, 15),
                            Phone = "+7 900 111-22-33", Address = "ул. Ленина, 10" },
                new Patient { FullName = "Ковалева Елена", BirthDate = new DateTime(1990, 8, 22),
                            Phone = "+7 900 222-33-44", Address = "ул. Пушкина, 5" },
                new Patient { FullName = "Николаев Дмитрий", BirthDate = new DateTime(1978, 3, 10),
                            Phone = "+7 900 333-44-55", Address = "пр. Мира, 15" }
            };

            context.Patients.AddRange(patients);
            context.SaveChanges();

            // Добавляем записи на прием
            var appointments = new Appointment[]
            {
                new Appointment { PatientId = 1, DoctorId = 1,
                                AppointmentDate = DateTime.Today.AddDays(1).AddHours(10),
                                Status = "Запланирован" },
                new Appointment { PatientId = 2, DoctorId = 3,
                                AppointmentDate = DateTime.Today.AddDays(2).AddHours(14),
                                Status = "Запланирован" },
                new Appointment { PatientId = 3, DoctorId = 2,
                                AppointmentDate = DateTime.Today.AddDays(3).AddHours(11),
                                Status = "Запланирован" }
            };

            context.Appointments.AddRange(appointments);
            context.SaveChanges();

            Console.WriteLine("База данных создана с тестовыми данными!");
        }
    }
}
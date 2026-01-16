using PolyclinicDB.Database;
using PolyclinicDB.Services;
using System;
using System.Linq;

namespace PolyclinicDB.UI
{
    public class ConsoleUI
    {
        private readonly DatabaseContext _context;
        private readonly PatientService _patientService;
        private readonly DoctorService _doctorService;
        private readonly AppointmentService _appointmentService;

        public ConsoleUI()
        {
            _context = new DatabaseContext();
            _patientService = new PatientService(_context);
            _doctorService = new DoctorService(_context);
            _appointmentService = new AppointmentService(_context);
        }

        public void Run()
        {
            DatabaseInitializer.Initialize(_context);

            Console.WriteLine("=== СИСТЕМА УПРАВЛЕНИЯ ПОЛИКЛИНИКОЙ ===");

            while (true)
            {
                Console.WriteLine("\nГЛАВНОЕ МЕНЮ:");
                Console.WriteLine("1. Управление пациентами");
                Console.WriteLine("2. Управление врачами");
                Console.WriteLine("3. Записи на прием");
                Console.WriteLine("4. Показать все данные");
                Console.WriteLine("0. Выход");

                Console.Write("Выберите действие: ");
                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        PatientMenu();
                        break;
                    case "2":
                        DoctorMenu();
                        break;
                    case "3":
                        AppointmentMenu();
                        break;
                    case "4":
                        ShowAllData();
                        break;
                    case "0":
                        Console.WriteLine("Выход из программы...");
                        return;
                    default:
                        Console.WriteLine("Неверный выбор!");
                        break;
                }
            }
        }

        private void PatientMenu()
        {
            while (true)
            {
                Console.WriteLine("\n--- УПРАВЛЕНИЕ ПАЦИЕНТАМИ ---");
                Console.WriteLine("1. Показать всех пациентов");
                Console.WriteLine("2. Добавить пациента");
                Console.WriteLine("3. Обновить данные пациента");
                Console.WriteLine("4. Удалить пациента");
                Console.WriteLine("0. Назад");

                Console.Write("Выберите: ");
                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        var patients = _patientService.GetAllPatients();
                        Console.WriteLine("\nСписок пациентов:");
                        foreach (var p in patients)
                        {
                            Console.WriteLine($"ID: {p.Id}, ФИО: {p.FullName}, Телефон: {p.Phone}");
                        }
                        break;

                    case "2":
                        Console.Write("ФИО: ");
                        var name = Console.ReadLine();
                        Console.Write("Дата рождения (гггг-мм-дд): ");
                        DateTime.TryParse(Console.ReadLine(), out DateTime birthDate);
                        Console.Write("Телефон: ");
                        var phone = Console.ReadLine();
                        Console.Write("Адрес: ");
                        var address = Console.ReadLine();

                        _patientService.AddPatient(name, birthDate, phone, address);
                        break;

                    case "3":
                        Console.Write("ID пациента: ");
                        if (int.TryParse(Console.ReadLine(), out int patientId))
                        {
                            Console.Write("Новый телефон: ");
                            var newPhone = Console.ReadLine();
                            Console.Write("Новый адрес: ");
                            var newAddress = Console.ReadLine();

                            if (_patientService.UpdatePatient(patientId, newPhone, newAddress))
                                Console.WriteLine("Данные обновлены!");
                            else
                                Console.WriteLine("Пациент не найден!");
                        }
                        break;

                    case "4":
                        Console.Write("ID пациента для удаления: ");
                        if (int.TryParse(Console.ReadLine(), out int deleteId))
                        {
                            if (_patientService.DeletePatient(deleteId))
                                Console.WriteLine("Пациент удален!");
                            else
                                Console.WriteLine("Пациент не найден!");
                        }
                        break;

                    case "0":
                        return;
                }
            }
        }

        private void DoctorMenu()
        {
            while (true)
            {
                Console.WriteLine("\n--- УПРАВЛЕНИЕ ВРАЧАМИ ---");
                Console.WriteLine("1. Показать всех врачей");
                Console.WriteLine("2. Добавить врача");
                Console.WriteLine("3. Обновить кабинет врача");
                Console.WriteLine("4. Удалить врача");
                Console.WriteLine("0. Назад");

                Console.Write("Выберите: ");
                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        var doctors = _doctorService.GetAllDoctors();
                        Console.WriteLine("\nСписок врачей:");
                        foreach (var d in doctors)
                        {
                            Console.WriteLine($"ID: {d.Id}, ФИО: {d.FullName}, Специализация: {d.Specialization}, Кабинет: {d.RoomNumber}");
                        }
                        break;

                    case "2":
                        Console.Write("ФИО врача: ");
                        var name = Console.ReadLine();
                        Console.Write("Специализация: ");
                        var spec = Console.ReadLine();
                        Console.Write("Номер кабинета: ");
                        var room = Console.ReadLine();

                        _doctorService.AddDoctor(name, spec, room);
                        break;

                    case "3":
                        Console.Write("ID врача: ");
                        if (int.TryParse(Console.ReadLine(), out int doctorId))
                        {
                            Console.Write("Новый кабинет: ");
                            var newRoom = Console.ReadLine();

                            if (_doctorService.UpdateDoctor(doctorId, newRoom))
                                Console.WriteLine("Данные обновлены!");
                            else
                                Console.WriteLine("Врач не найден!");
                        }
                        break;

                    case "4":
                        Console.Write("ID врача для удаления: ");
                        if (int.TryParse(Console.ReadLine(), out int deleteId))
                        {
                            if (_doctorService.DeleteDoctor(deleteId))
                                Console.WriteLine("Врач удален!");
                            else
                                Console.WriteLine("Врач не найден!");
                        }
                        break;

                    case "0":
                        return;
                }
            }
        }

        private void AppointmentMenu()
        {
            while (true)
            {
                Console.WriteLine("\n--- ЗАПИСИ НА ПРИЕМ ---");
                Console.WriteLine("1. Показать все записи");
                Console.WriteLine("2. Создать запись");
                Console.WriteLine("3. Записи пациента");
                Console.WriteLine("4. Записи врача");
                Console.WriteLine("5. Свободное время врача");
                Console.WriteLine("6. Перенести запись");
                Console.WriteLine("7. Отменить запись");
                Console.WriteLine("8. Изменить статус");
                Console.WriteLine("0. Назад");

                Console.Write("Выберите: ");
                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        ShowAllAppointments();
                        break;

                    case "2":
                        CreateAppointment();
                        break;

                    case "3":
                        ShowPatientAppointments();
                        break;

                    case "4":
                        ShowDoctorAppointments();
                        break;

                    case "5":
                        CheckDoctorAvailability();
                        break;

                    case "6":
                        RescheduleAppointment();
                        break;

                    case "7":
                        CancelAppointment();
                        break;

                    case "8":
                        ChangeAppointmentStatus();
                        break;

                    case "0":
                        return;
                }
            }
        }

        private void ShowAllAppointments()
        {
            var appointments = _appointmentService.GetAllAppointments();

            Console.WriteLine("\nВсе записи на прием:");
            Console.WriteLine("ID | Дата | Пациент | Врач | Статус");
            Console.WriteLine("--------------------------------------");

            foreach (var a in appointments)
            {
                Console.WriteLine($"{a.Id} | {a.AppointmentDate:dd.MM.yyyy HH:mm} | " +
                                $"{a.Patient?.FullName} | {a.Doctor?.FullName} | {a.Status}");
            }
        }

        private void CreateAppointment()
        {
            Console.WriteLine("\n--- СОЗДАНИЕ ЗАПИСИ ---");

            // Показать пациентов
            Console.WriteLine("\nПациенты:");
            var patients = _patientService.GetAllPatients();
            foreach (var p in patients)
            {
                Console.WriteLine($"ID: {p.Id}, ФИО: {p.FullName}");
            }

            Console.Write("\nВведите ID пациента: ");
            if (!int.TryParse(Console.ReadLine(), out int patientId))
            {
                Console.WriteLine("Неверный ID!");
                return;
            }

            // Показать врачей
            Console.WriteLine("\nВрачи:");
            var doctors = _doctorService.GetAllDoctors();
            foreach (var d in doctors)
            {
                Console.WriteLine($"ID: {d.Id}, ФИО: {d.FullName}, Специализация: {d.Specialization}");
            }

            Console.Write("\nВведите ID врача: ");
            if (!int.TryParse(Console.ReadLine(), out int doctorId))
            {
                Console.WriteLine("Неверный ID!");
                return;
            }

            // Выбор даты
            Console.Write("Введите дату (гггг-мм-дд): ");
            if (!DateTime.TryParse(Console.ReadLine(), out DateTime date))
            {
                Console.WriteLine("Неверная дата!");
                return;
            }

            // Показать свободное время
            var availableTimes = _appointmentService.GetAvailableTimes(doctorId, date);
            if (!availableTimes.Any())
            {
                Console.WriteLine("Нет свободного времени в этот день!");
                return;
            }

            Console.WriteLine("\nСвободное время:");
            for (int i = 0; i < availableTimes.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {availableTimes[i]:HH:mm}");
            }

            Console.Write("Выберите время (номер): ");
            if (!int.TryParse(Console.ReadLine(), out int timeIndex) || timeIndex < 1 || timeIndex > availableTimes.Count)
            {
                Console.WriteLine("Неверный выбор!");
                return;
            }

            var selectedTime = availableTimes[timeIndex - 1];

            // Создание записи
            _appointmentService.AddAppointment(patientId, doctorId, selectedTime);
        }

        private void ShowPatientAppointments()
        {
            Console.Write("Введите ID пациента: ");
            if (int.TryParse(Console.ReadLine(), out int patientId))
            {
                var appointments = _appointmentService.GetAppointmentsByPatient(patientId);

                if (appointments.Any())
                {
                    Console.WriteLine($"\nЗаписи пациента (ID: {patientId}):");
                    foreach (var a in appointments)
                    {
                        Console.WriteLine($"Дата: {a.AppointmentDate:dd.MM.yyyy HH:mm}, " +
                                        $"Врач: {a.Doctor?.FullName}, Статус: {a.Status}");
                    }
                }
                else
                {
                    Console.WriteLine("Записей не найдено.");
                }
            }
        }

        private void ShowDoctorAppointments()
        {
            Console.Write("Введите ID врача: ");
            if (int.TryParse(Console.ReadLine(), out int doctorId))
            {
                var appointments = _appointmentService.GetAppointmentsByDoctor(doctorId);

                if (appointments.Any())
                {
                    Console.WriteLine($"\nЗаписи врача (ID: {doctorId}):");
                    foreach (var a in appointments)
                    {
                        Console.WriteLine($"Дата: {a.AppointmentDate:dd.MM.yyyy HH:mm}, " +
                                        $"Пациент: {a.Patient?.FullName}, Статус: {a.Status}");
                    }
                }
                else
                {
                    Console.WriteLine("Записей не найдено.");
                }
            }
        }

        private void CheckDoctorAvailability()
        {
            Console.Write("Введите ID врача: ");
            if (!int.TryParse(Console.ReadLine(), out int doctorId))
            {
                Console.WriteLine("Неверный ID!");
                return;
            }

            Console.Write("Введите дату (гггг-мм-дд): ");
            if (!DateTime.TryParse(Console.ReadLine(), out DateTime date))
            {
                Console.WriteLine("Неверная дата!");
                return;
            }

            var availableTimes = _appointmentService.GetAvailableTimes(doctorId, date);

            if (availableTimes.Any())
            {
                Console.WriteLine($"\nСвободное время на {date:dd.MM.yyyy}:");
                foreach (var time in availableTimes)
                {
                    Console.WriteLine($"  {time:HH:mm}");
                }
            }
            else
            {
                Console.WriteLine("Нет свободного времени.");
            }
        }

        private void RescheduleAppointment()
        {
            Console.Write("Введите ID записи: ");
            if (!int.TryParse(Console.ReadLine(), out int appointmentId))
            {
                Console.WriteLine("Неверный ID!");
                return;
            }

            Console.Write("Введите новую дату (гггг-мм-дд): ");
            if (!DateTime.TryParse(Console.ReadLine(), out DateTime newDate))
            {
                Console.WriteLine("Неверная дата!");
                return;
            }

            if (_appointmentService.UpdateAppointment(appointmentId, newDate))
                Console.WriteLine("Запись перенесена!");
            else
                Console.WriteLine("Ошибка переноса!");
        }

        private void CancelAppointment()
        {
            Console.Write("Введите ID записи: ");
            if (!int.TryParse(Console.ReadLine(), out int appointmentId))
            {
                Console.WriteLine("Неверный ID!");
                return;
            }

            Console.Write("Вы уверены? (да/нет): ");
            if (Console.ReadLine()?.ToLower() == "да")
            {
                if (_appointmentService.DeleteAppointment(appointmentId))
                    Console.WriteLine("Запись отменена!");
                else
                    Console.WriteLine("Запись не найдена!");
            }
        }

        private void ChangeAppointmentStatus()
        {
            Console.Write("Введите ID записи: ");
            if (!int.TryParse(Console.ReadLine(), out int appointmentId))
            {
                Console.WriteLine("Неверный ID!");
                return;
            }

            Console.WriteLine("Доступные статусы:");
            Console.WriteLine("1. Запланирован");
            Console.WriteLine("2. Завершен");
            Console.WriteLine("3. Отменен");

            Console.Write("Выберите статус: ");
            var statusChoice = Console.ReadLine();

            string status = statusChoice switch
            {
                "1" => "Запланирован",
                "2" => "Завершен",
                "3" => "Отменен",
                _ => null
            };

            if (status != null)
            {
                if (_appointmentService.UpdateAppointmentStatus(appointmentId, status))
                    Console.WriteLine("Статус изменен!");
                else
                    Console.WriteLine("Запись не найдена!");
            }
            else
            {
                Console.WriteLine("Неверный выбор статуса!");
            }
        }

        private void ShowAllData()
        {
            Console.WriteLine("\n=== ВСЕ ДАННЫЕ С JOIN ===");

            // Пациенты с записями
            Console.WriteLine("\nПациенты и их записи:");
            var patients = _patientService.GetAllPatients();
            foreach (var patient in patients)
            {
                Console.WriteLine($"\nПациент: {patient.FullName}");
                var appointments = _appointmentService.GetAppointmentsByPatient(patient.Id);
                if (appointments.Any())
                {
                    Console.WriteLine("  Записи:");
                    foreach (var app in appointments)
                    {
                        Console.WriteLine($"    - К врачу: {app.Doctor?.FullName}, Дата: {app.AppointmentDate:dd.MM.yyyy HH:mm}");
                    }
                }
            }

            // Врачи с записями
            Console.WriteLine("\nВрачи и их записи:");
            var doctors = _doctorService.GetAllDoctors();
            foreach (var doctor in doctors)
            {
                Console.WriteLine($"\nВрач: {doctor.FullName} ({doctor.Specialization})");
                var appointments = _appointmentService.GetAppointmentsByDoctor(doctor.Id);
                if (appointments.Any())
                {
                    Console.WriteLine("  Записи:");
                    foreach (var app in appointments)
                    {
                        Console.WriteLine($"    - Пациент: {app.Patient?.FullName}, Дата: {app.AppointmentDate:dd.MM.yyyy HH:mm}");
                    }
                }
            }
        }
    }
}
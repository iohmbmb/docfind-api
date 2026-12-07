using Bogus;
using HealthcareAPI.Migrations;
using HealthcareAPI.Models;
using Microsoft.AspNetCore.Identity;

namespace HealthcareAPI.DataSeeders;
public static class MedicalDataSeeder
{
    public static void SeedMedicalSystem(AppDbContext context)
    {
        var usrMock = context.Users.ToList();
        var unavailableMocks = context.UnavailabilityPeriod.Where(u => u.IsMock == true).ToList();
        var workHoursMock = context.DoctorWorkingHours.Where(w => w.IsMock == true).ToList();
        var docMocks = context.Doctors.Where(d => d.IsMock == true).ToList();
        context.Users.RemoveRange(usrMock);
        context.Doctors.RemoveRange(docMocks);
        context.DoctorWorkingHours.RemoveRange(workHoursMock);
        context.UnavailabilityPeriod.RemoveRange(unavailableMocks);
        
        context.SaveChanges();
        
        const string testMail = "test@test.com";
        const string testPassword = "Testpassword1@";
        var hasher = new PasswordHasher<Users>();

        var usrFaker = new Faker<Users>()
            .RuleFor(u => u.Id, f => Guid.NewGuid())
            .RuleFor(u => u.Email, f => testMail)
            .RuleFor(u => u.PasswordHash, f => testPassword)
            .RuleFor(u => u.FirstName, f => f.Name.FirstName())
            .RuleFor(u => u.LastName, f => f.Name.LastName())
            .RuleFor(u => u.Role, f => Users.UserRole.Patient)
            .RuleFor(u => u.ImagePath, (f, u) => $"https://eu.ui-avatars.com/api/?name={u.FirstName}+{u.LastName}&background=random");
        
        Users usr = usrFaker.Generate();
        var patient = new Users
        {
            Id = usr.Id,
            Email = usr.Email,
            FirstName = usr.FirstName,
            LastName = usr.LastName,
            Role = usr.Role,
            ImagePath = usr.ImagePath
        };
        patient.PasswordHash = hasher.HashPassword(patient, usr.PasswordHash);
        Users ret = patient;
        context.Users.Add(patient);

        var newPatientOptions = new[] { "Initial Consultation", "Comprehensive Intake", "First-time Assessment", "New Patient Screening" };
        var existingPatientOptions = new[] { "Routine Follow-up", "Prescription Refill Visit", "Chronic Care Review", "Results Discussion" };
        
        var priorityAnchor = (Suburb:"Suburb", Postcode:"XXXX", Lat:1.8130f, Lng:1.3882f);

        var doctorTestFaker = new Faker<Doctors>()
            .RuleFor(d => d.Id, f => Guid.NewGuid())
            .RuleFor(d => d.FirstName, f => f.Name.FirstName())
            .RuleFor(d => d.LastName, f => f.Name.LastName())
            .RuleFor(d => d.Specialty,
                f => f.PickRandom(new[]
                {
                    PracticeSpecialty.Physiotherapy, PracticeSpecialty.GeneralPractice, PracticeSpecialty.Dietitian,
                    PracticeSpecialty.Podiatry, PracticeSpecialty.Cardiology, PracticeSpecialty.Chiropractor
                }))
            .RuleFor(d => d.Email, f => "test.doc@test.com")
            .RuleFor(d => d.PasswordHash, f => "Superdocpassword1@")
            .RuleFor(d => d.HourlyRate, f => f.PickRandom(new[] { 15f, 20f, 25f, 30f, 35f, 40f }))
            .RuleFor(d => d.Role, f => Users.UserRole.Doctor)
            .RuleFor(d => d.Preference,
                f => f.PickRandom(new[]
                    { LocationPreference.Hybrid, LocationPreference.Remote, LocationPreference.InPerson }))
            .RuleFor(d => d.Status,
                f => f.PickRandom(new[] { Availability.Available, Availability.Away, Availability.Busy }))
            .RuleFor(d => d.ConsultationType,
                f => new ConsultationType() { New = newPatientOptions, Existing = existingPatientOptions })
            .RuleFor(d => d.ImagePath, (f, d) => $"https://eu.ui-avatars.com/api/?name={d.FirstName}+{d.LastName}&background=random")
            .RuleFor(d => d.PracticePhone, f => f.Phone.PhoneNumber("01 ## ## ## ##"))
            .RuleFor(d => d.Biography, f => f.Lorem.Paragraph(10))
            .FinishWith((f, d) =>
            {
                d.Latitude = priorityAnchor.Lat;
                d.Longitude = priorityAnchor.Lng;
        
                d.PracticeName = $"Cabinet du Dr. {d.LastName}";
                d.PracticeAddress = $"{f.Address.BuildingNumber()} {f.Address.StreetName()}";
                d.PracticeSuburb = priorityAnchor.Suburb;
                d.PracticeState = "State";
                d.PracticePostcode = priorityAnchor.Postcode;

                d.FirstName = $"Dr. {d.FirstName}";
                d.IsMock = true;
            });
        
        Doctors request = doctorTestFaker.Generate();
        var doctor = new Doctors
        {
            Id = request.Id,
            Email = request.Email,
            FirstName = request.FirstName,
            LastName = request.LastName,
            Role = request.Role,
            Specialty = request.Specialty ?? PracticeSpecialty.GeneralPractice,
            PracticeName = request.PracticeName,
            PracticeAddress = request.PracticeAddress,
            PracticeSuburb = request.PracticeSuburb,
            PracticeState = request.PracticeState,
            PracticePostcode = request.PracticePostcode,
            PracticePhone = request.PracticePhone,
            Biography = request.Biography,
            Preference = request.Preference ?? LocationPreference.Hybrid,
            Status = request.Status ?? Availability.Available,
            HourlyRate = request.HourlyRate,
            Longitude = request.Longitude ?? 0,
            Latitude = request.Latitude ?? 0,
            IsMock = false
        };
        if (request.PasswordHash != null) doctor.PasswordHash = hasher.HashPassword(doctor, request.PasswordHash);
        ret = doctor;
        context.Doctors.Add(doctor); 

        var doctorFaker = new Faker<Doctors>("fr")
            .RuleFor(d => d.Id, f => Guid.NewGuid())
            .RuleFor(d => d.FirstName, f => f.Name.FirstName())
            .RuleFor(d => d.LastName, f => f.Name.LastName())
            .RuleFor(d => d.Specialty,
                f => f.PickRandom(new[]
                {
                    PracticeSpecialty.Physiotherapy, PracticeSpecialty.GeneralPractice, PracticeSpecialty.Dietitian,
                    PracticeSpecialty.Podiatry, PracticeSpecialty.Cardiology, PracticeSpecialty.Chiropractor
                }))
            .RuleFor(d => d.Email, (f, d) => f.Internet.Email(d.FirstName, d.LastName))
            .RuleFor(d => d.HourlyRate, f => f.PickRandom(new[] { 15f, 20f, 25f, 30f, 35f, 40f }))
            .RuleFor(d => d.Role, f => Users.UserRole.Doctor)
            .RuleFor(d => d.Preference,
                f => f.PickRandom(new[]
                    { LocationPreference.Hybrid, LocationPreference.Remote, LocationPreference.InPerson }))
            .RuleFor(d => d.Status,
                f => f.PickRandom(new[] { Availability.Available, Availability.Away, Availability.Busy }))
            .RuleFor(d => d.ConsultationType,
                f => new ConsultationType() { New = newPatientOptions, Existing = existingPatientOptions })
            .RuleFor(d => d.ImagePath, (f, d) => $"https://eu.ui-avatars.com/api/?name={d.FirstName}+{d.LastName}&background=random")
            .RuleFor(d => d.PracticePhone, f => f.Phone.PhoneNumber("01 ## ## ## ##"))
            .RuleFor(d => d.Biography, f => f.Lorem.Paragraph(10))
            .FinishWith((f, d) =>
            {
                d.Latitude = priorityAnchor.Lat;
                d.Longitude = priorityAnchor.Lng;
        
                d.PracticeName = $"Cabinet du Dr. {d.LastName}";
                d.PracticeAddress = $"{f.Address.BuildingNumber()} {f.Address.StreetName()}";
                d.PracticeSuburb = priorityAnchor.Suburb;
                d.PracticeState = "State";
                d.PracticePostcode = priorityAnchor.Postcode;

                d.FirstName = $"Dr. {d.FirstName}";
                d.IsMock = true;
            });

        List<Doctors> doctors = doctorFaker.Generate(100);
        context.Doctors.AddRange(doctors);

        var workDays = new[] { DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday, DayOfWeek.Friday };
        var workHourFaker = new Faker<DoctorWorkingHours>()
            .RuleFor(w => w.Id, f => Guid.NewGuid())
            .RuleFor(w => w.Day, f => f.PickRandom(workDays))
            .RuleFor(w => w.StartTime,
                f => TimeOnly.FromTimeSpan(f.PickRandom(new[] { TimeSpan.FromHours(8), TimeSpan.FromHours(9) })))
            .RuleFor(w => w.EndTime,                    
                f => TimeOnly.FromTimeSpan(f.PickRandom(new[] { TimeSpan.FromHours(16), TimeSpan.FromHours(17) })))
            .FinishWith((f, w) => w.IsMock = true);

        var allWorkHours = new List<DoctorWorkingHours>();
        foreach(var d in doctors){
            var shiftsForThisDoc = workHourFaker
                .RuleFor(w => w.DoctorId, d.Id)
                .Generate(3);
            allWorkHours.AddRange(shiftsForThisDoc);
        }
        context.DoctorWorkingHours.AddRange(allWorkHours);

        var unavailabilityFaker = new Faker<UnavailabilityPeriod>()
            .RuleFor(u => u.Id, f => Guid.NewGuid())
            .RuleFor(u => u.DoctorId, f => f.PickRandom(doctors).Id)
            .RuleFor(u => u.StartDate, f => DateOnly.FromDateTime(f.Date.Soon(30)))
            .RuleFor(u => u.EndDate, (f, u) => u.StartDate.AddDays(f.Random.Number(1, 5)))
            .FinishWith((f, u) => u.IsMock = true);
        
        List<UnavailabilityPeriod> unavailabilityPeriods = unavailabilityFaker.Generate(100);
        context.UnavailabilityPeriod.AddRange(unavailabilityPeriods);
    
        context.SaveChanges();
        Console.WriteLine("Old medical seeds cleared and fresh ones successfully generated!");
    }
}

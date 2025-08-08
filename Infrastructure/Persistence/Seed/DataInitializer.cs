using MathNet.Numerics.Distributions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using MadrasatyBackend.Domain.Constants;
using MadrasatyBackend.Domain.Entities;
using MadrasatyBackend.Domain.Entities.Users;
using MadrasatyBackend.Domain.Enums;

namespace MadrasatyBackend.Infrastructure.Persistence.Seed;

public partial class ApplicationDbContextInitialiser   // : DropCreateDatabaseIfModelChanges<MadrasatyBackendDbContext>  // DropCreateDatabaseAlways
{
    private readonly Random _r = new Random(Guid.NewGuid().GetHashCode());
    private const int NUMBERS_COUNT = 10;

    private int GetRandom(int max = 100, int min = 0)
    {
        return GetRandomNumbers(max, min, NUMBERS_COUNT)[0];
    }

    private int[] GetRandomNumbers(int max = 100, int min = 0, int count = NUMBERS_COUNT)
    {
        if (min > max)
        {
            var x = max;
            max   = min;
            min   = x;
        }

        var results = new int[count];

        for (int k = 0; k < NUMBERS_COUNT; k++)  // count
        {
            // var normalDist = new Normal(_r.Next(20, 90), _r.Next(40, 80));
            // var normalDist = new Normal(_r.Next(25, 80), _r.Next(50, 75));
            // var normalDist = new Normal(_r.Next(10, 88), _r.Next(50, 75));
            var normalDist = new Normal(_r.Next(min, (int)(0.8 * max)), _r.Next((int)(0.5 * max), (int)(0.75 * max)));

            for (int i = 0; i < count; i++)
            {
                var value  = normalDist.Sample();      // results[i] = RandomNumberGenerator.GetInt32(0, r2.Next(1, 101));

                if (value < min)  value = min;         // + _r.Next(2, 11);
                if (value >= max) value = max - 1;     // - _r.Next(2, 11);
                //if (value < min || value >= max)
                //    value = _r.Next(min, max);

                results[i] = (int)Math.Floor(Math.Truncate(value * 100) / 100);
            }
        }

        return results;
    }

    private async Task SeedSampleDataAsync()
    {
        AddPersonnel(true);
        AddTeachers(true);
        // AddStudents();
        _context.SaveChanges();

        AddDisciplines(true, 1);
        _context.SaveChanges();

        AddTerms(true, 1, 365);
        _context.SaveChanges();

        AddStudents(true);
        _context.SaveChanges();

        AddCourseAndEnrolleStudents(true, 1, 1);
        _context.SaveChanges();

        AddExams(true);
        _context.SaveChanges();

        AddExamNotes(false);

        AddClassrooms();
        _context.SaveChanges();

        AddSeances(true, 1);

        AddTasmiis(true);
        AddMoutouns();
        AddPresences(false);
        AddPoems();
        // AddLearningErrors();
        AddDocuments();
        AddEvents();
        //AddExercises();
        //AddExerciseSolutions();
        AddRules();
        AddVacances();

        _context.SaveChanges();

        //base.Seed(_context);
    }

    private List<School> AddSchools(bool skipIfNotEmpty = true)
    {
        if (skipIfNotEmpty && _context.Schools.Any())
        {
            return new List<School>();
        }

        var schools = new List<School>();

        for (int i = 0; i < SeedConsts.Schools.Length; i++)
        {
            var fakeTVA     = GetRandom(999, 100).ToString() +
                              GetRandom(999, 100).ToString() +
                              GetRandom(999, 100).ToString() +
                              GetRandom(99, 10).ToString();

            var countryIdx  = GetRandom(SeedConsts.Countries.Length);
            var siretIdx    = GetRandom(SeedConsts.Countries.Length);
            var cityIdx     = GetRandom(SeedConsts.Countries.Length);

            schools.Add(new School()
            {
                Name        = SeedConsts.Schools[i],
                CompanyName = SeedConsts.Schools[i],
                Country     = SeedConsts.Countries[countryIdx],
                Siret       = SeedConsts.SIRETs[siretIdx],
                City        = SeedConsts.Cities[cityIdx],
                ZipCode     = DataGenerator.GetRandomZipCode(),
                Street      = DataGenerator.GetRandomStreet(),

                CodeTVA     = $"FR{fakeTVA}",
            });
        }

        _context.Schools.AddRange(schools);

        return schools;
    }

    private void AddPersonnel(bool skipIfNotEmpty, int parentSchoolId = 1)
    {
        if (skipIfNotEmpty && _context.Personnels.Any())
        {
            return;
        }

        var users = new List<Personnel>();

        foreach (var firstName in SeedConsts.FirstNames)
        {
            var lastName  = SeedConsts.LastNames[GetRandom(SeedConsts.LastNames.Length, 1)];
            var personnel = AddUser(UserType.Personnel, firstName, lastName, parentSchoolId) as Personnel;

            users.Add(personnel);
        }

        _context.Personnels.AddRange(users);

        return;
    }

    private void AddTeachers(bool skipIfNotEmpty, int parentSchoolId = 1)
    {
        if (skipIfNotEmpty && _context.Teachers.Any())
        {
            return;
        }

        var teachers = new List<Teacher>();

        foreach (var firstName in SeedConsts.FirstNames)
        {
            var lastName = SeedConsts.LastNames[GetRandom(SeedConsts.LastNames.Length, 1)];
            var teacher  = AddUser(UserType.Teacher, firstName, lastName, parentSchoolId) as Teacher;

            teachers.Add(teacher);
        }

        _context.Teachers.AddRange(teachers);

        return;
    }

    private void AddStudents(bool skipIfNotEmpty)
    {
        if (skipIfNotEmpty && _context.Students.Any())
        {
            return;
        }

        var schoolsCount = _context.Schools.Count();
        var terms        = _context.Terms.ToList();
        var students     = new List<Student>();

        for (int school = 1; school <= schoolsCount; school++)
        {
            foreach (var firstName in SeedConsts.FirstNames)
            {
                foreach (var lastName in SeedConsts.LastNames)
                {
                    var student   = AddUser(UserType.Student, firstName, lastName, school) as Student;
                    student.Terms = terms;

                    students.Add(student);
                }
            }
        }

        _context.Students.AddRange(students);
    }

    private Member AddUser(UserType userType, string firstName, string lastName, int parentSchoolId)
    {
        Member user = userType switch
        {
            UserType.Personnel => new Personnel(),
            UserType.Teacher   => new Teacher(),
            UserType.Student   => new Student(),

            _ => new Member(),
        };

        var tld = userType == UserType.Student ? "edu" : "com";

        user.FirstName      = firstName;
        user.LastName       = lastName;
        user.UserName       = $"{firstName}@{lastName}.{tld}";
        user.Email          = $"{firstName}@{lastName}.{tld}";
 
        user.BirthDate      = DataGenerator.GeneratePastDate(6 * 12, 31 * 12);
        user.CreatedOn      = DataGenerator.GeneratePastDate(1 * 12, 11 * 12);

        user.City           = SeedConsts.Cities[GetRandom(SeedConsts.Cities.Length)];
        user.Country        = SeedConsts.Countries[GetRandom(SeedConsts.Countries.Length)];
        user.Female         = GetRandom(2, 0) == 0;
        //user.Profession   = "Student";
        user.EmailConfirmed = true;
        user.ZipCode        = DataGenerator.GetRandomZipCode();
        user.Street         = DataGenerator.GetRandomStreet();
        user.PhoneNumber    = DataGenerator.GetRandomPhone();
        user.PhoneNumberConfirmed = true;

        user.ParentEmail    = "admin@admin";
        user.SkypeId        = $"{firstName}.{lastName}";

        user.SchoolId       = parentSchoolId;

        user.SecurityStamp  = Guid.NewGuid().ToString();
        user.PasswordHash   = _userManager.PasswordHasher.HashPassword(user, "P@ssword123");

        return user;
    }

    private List<Discipline> AddDisciplines(bool skipIfNotEmpty, int parentSchoolId)
    {
        if (skipIfNotEmpty && _context.Disciplines.Any())
        {
            return new List<Discipline>();
        }

        var disciplines     = new List<Discipline>();

        for (int i = 0; i < SeedConsts.Disciplines.Length; i++)
        {
            disciplines.Add(new Discipline()
            {
                Name        = SeedConsts.Disciplines[i],
                Description = SeedConsts.Disciplines[i],
                SchoolId    = parentSchoolId,
            });
        }

        _context.Disciplines.AddRange(disciplines);

        return disciplines;
    }

    private void AddCourseAndEnrolleStudents(bool skipIfNotEmpty, int parentSchoolId, int teacherId)
    {
        if (skipIfNotEmpty && _context.Courses.Any())
        {
            return;
        }

        int k             = 0;
        //var levels      = GetRandomNumbers(5, 1, SeedConsts.Disciplines.Length * SeedConsts.Courses.Length);
        var activeStates  = GetRandomNumbers(2, 0, SeedConsts.Disciplines.Length * SeedConsts.Courses.Length);

        var students      = _context.Students.Where(s => s.SchoolId == parentSchoolId).ToList();
        var studentsCount = students.Count();
        var terms         = _context.Terms.ToList();
        var courses       = new List<Course>();
        var coursesCount  = SeedConsts.Courses.Length;

        for (int discipline = 0; discipline < SeedConsts.Disciplines.Length; discipline++)
        {
            for (int i = 0; i < SeedConsts.Courses.Length; i++)
            {
                var course           = SeedConsts.Courses[i];
                var enrolledStudents = students.Where(s => s.Id % coursesCount == i % coursesCount)
                                               .OrderBy(s => _r.Next())
                                               .Take(GetRandom(SeedConsts.StudentsPerCourse))
                                               .ToList();

                courses.Add(new Course()
                {
                    DisciplineId = discipline + 1,
                    TeacherId = teacherId,

                    Name         = $"{course} (Discipline = {SeedConsts.Disciplines[discipline]})",

                    Coefficient  = GetRandom(5, 1),

                    Level        = i % 4,                 // levels[k],             // GetRandom(5, 1),
                    Active       = activeStates[k] == 1,  // GetRandom(2, 0) == 1

                    Terms        = terms,
                    Students     = enrolledStudents,
                });

                k++;
            }
        }

        _context.Courses.AddRange(courses);
    }

    private List<Term> AddTerms(bool skipIfNotEmpty, int parentSchoolId = 1, int recurrenceInDays = 365)
    {
        if (skipIfNotEmpty && _context.Terms.Any())
        {
            return new List<Term>();
        }

        var terms = new List<Term>();

        for (int year = 2019; year < SeedConsts.HistoryInYears + 2019; year++)
        {
            for (int i = 0; i < SeedConsts.Terms.Length; i++)
            {
                terms.Add(new Term()
                {
                    SchoolId   = parentSchoolId,

                    Recurrence = recurrenceInDays,
                    StartDate  = new DateTime(year, SeedConsts.StartMonths[i], 1),
                    //EndDate  = new DateTime(year, SeedConsts.StartMonths[i] + (recurrenceInDays / 30) - 1, 24),
                    EndDate    = new DateTime(year, SeedConsts.EndMonths[i], 25),

                    Name       = $"{SeedConsts.Terms[i]} {year}",
                });
            }
        }

        _context.Terms.AddRange(terms);

        return terms;
    }

    private void AddExams(bool skipIfNotEmpty, int parentSchoolId = 1)
    {
        if (skipIfNotEmpty && _context.Examens.Any())
        {
            return;
        }

        // Number of Exams per Student = (Number of Courses) * (Number of Terms) * (Number of Exams / Term)

        var courses      = _context.Courses.ToList();
        var coursesCount = courses.Count(c => c.Discipline.SchoolId == parentSchoolId);
        var students     = _context.Students.Where(s => s.SchoolId == parentSchoolId).ToList();
        var exams        = new List<Examen>();

        foreach (var course in courses)
        {
            var courseName       = SeedConsts.Courses[GetRandom(SeedConsts.Courses.Length)];
            var enrolledStudents = courses.Where(c => c.Id == course.Id)
                                          .SelectMany(c => c.Students)
                                          .ToList();

            for (int year = 2019; year < SeedConsts.HistoryInYears + 2019; year++)
            {
                for (int k = 0; k < SeedConsts.Terms.Length; k++)
                {
                    foreach (var exam in SeedConsts.Exams)
                    {
                        var startDay     = GetRandom(30, 5);
                        var startHour    = GetRandom(17, 8);

                        exams.Add(new Examen()
                        {
                            TeacherId = 1,  
                            CourseId = course.Id,
                            TermId       = (year - 2019 + 1) * (k + 1),

                            StartDate    = new DateTime(year, SeedConsts.EndMonths[k], startDay, startHour, 0, 0),
                            EndDate      = new DateTime(year, SeedConsts.EndMonths[k], startDay, startHour + 2, 0, 0),

                            Name         = $"{courseName} - {SeedConsts.Terms[k]} {year} - {exam}",
                            IsDeleted    = false,
                            Coefficient  = GetRandom(5, 1),

                            Students     = enrolledStudents,
                        });
                    }
                }
            }
        }

        _context.Examens.AddRange(exams);

        return;
    }

    private void AddExamNotes(bool skipIfNotEmpty, int parentSchoolId = 1)
    {
        if (_context.ExamenNotes.Any())
        {
            if (skipIfNotEmpty)
                return;
            else
                _context.Database.ExecuteSqlRaw("DELETE FROM ExamenNotes");
        }

        var students  = _context.Students.ToList();    // .Where(student => student.SchoolId == parentSchoolId)
        var count     = _context.Database.SqlQueryRaw<int>("SELECT COUNT(*) AS total FROM ExamenStudent")
                                         .ToList()
                                         .FirstOrDefault();

        //var notes   = GetRandomNumbers(21, 0, count);

        var examNotes = new List<ExamenNote>();

        foreach (var student in students)
        {
            try
            {
                var examsCount = student.Examens?.Count() ?? 0;

                if (examsCount <= 0)
                    continue;

                foreach (var exam in student.Examens)
                {
                    var min = GetRandom(9, 0);       // exam.Id % 3 == 0 ? 0  : 10;
                    var max = GetRandom(21, min + 2);    // exam.Id % 3 == 0 ? 10 : 21;

                    try
                    {
                        int note = 0;
                        try
                        {
                            note = GetRandom(Math.Max(min, max), Math.Min(min, max));
                        }
                        catch (Exception e)
                        {
                            throw e;
                        }

                        examNotes.Add(new ExamenNote()
                        {
                            ExamenId = exam.Id,
                            Student  = student,
                            Note     = note
                        });
                    }
                    catch (Exception e)
                    {
                        throw e;
                    }
                }

                if (examNotes.Any())
                {
                    _context.ExamenNotes.AddRange(examNotes);
                    var records = _context.SaveChanges();

                    if (records <= 0)
                        throw new Exception("SaveChanges failed");

                    examNotes.Clear();
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }
    }

    private void AddSeances(bool skipIfNotEmpty, int parentSchoolId = 1)
    {
        if (skipIfNotEmpty && _context.Seances.Any())
        {
            return;
        }

        var courses       = _context.Courses.ToList();
        var coursesCount  = courses.Count();
        var terms         = _context.Terms.Where(c => c.SchoolId == parentSchoolId).ToList();
        var termsCount    = terms.Count();
        var classCount    = _context.Classrooms.Count(c => c.SchoolId == parentSchoolId);
        var teachersCount = _context.Personnels.Count(teacher => teacher.SchoolId == parentSchoolId);
        var seances       = new List<Seance>();

        for (int course = 0; course < coursesCount; course++)
        {
            var courseName = courses.Skip(course).First().Name;

            for (int year = 2019; year < SeedConsts.HistoryInYears + 2019; year++)
            {
                try
                {
                    for (int term = 0; term < termsCount; term++)
                    {
                        var termIdx = term % SeedConsts.Terms.Length;

                        for (int i = 1; i <= classCount; i++)
                        {
                            seances.Add(new Seance()
                            {
                                CourseId    = course + 1,
                                TermId      = term + 1,
                                ClassroomId = i,
                                TeacherId   = GetRandom(teachersCount, 1),
                                Title       = $"{courseName} - {SeedConsts.Terms[termIdx]} {year}",
                                Remarques   = "",
                                //RepeatEvery = 7,
                                StartDate   = new DateTime(year, SeedConsts.StartMonths[termIdx], 1, GetRandom(18, 8), 0, 0),
                                Duration    = new TimeSpan(GetRandom(4, 1), 0, 0),
                            });
                        }
                    }
                }
                finally
                {
                    if (seances.Any())
                    {
                        _context.Seances.AddRange(seances);
                        _context.SaveChanges();

                        seances.Clear();
                    }
                }
            }
        }
    }

    private void AddClassrooms()
    {
        if (_context.Classrooms.Any())
        {
            return;
        }

        var schoolsCount = _context.Schools.Count();
        var classrooms   = new List<Classroom>();

        for (int school = 1; school <= schoolsCount; school++)
        {
            var classroomsCount = 20;  // r().Next(5, 30);

            for (int i = 1; i <= classroomsCount; i++)
            {
                classrooms.Add(new Classroom()
                {
                    SchoolId        = school,

                    Name            = $"Salle {i}",
                    NumberChair     = GetRandom(25, 10),
                    NumberDesk      = GetRandom(25, 7),
                    NumberProjector = GetRandom(2, 0),
                });
            }
        }

        _context.Classrooms.AddRange(classrooms);
    }

    private void AddPresences(bool skipIfNotEmpty, int parentSchoolId = 1)
    {
        if (_context.Assiduites.Any())
        {
            if (skipIfNotEmpty)
                return;
            else
                _context.Database.ExecuteSqlRaw("DELETE FROM Assiduites");
        }

        var students       = _context.Students.ToList();
        var studentsCount  = students.Count(student => student.SchoolId == parentSchoolId);

        var presenceList   = new List<Assiduite>();

        int k              = 0;
        var presenceValues = GetRandomNumbers(2, 0, studentsCount * SeedConsts.StudentsPerCourse * SeedConsts.SeancesPerCourse);

        foreach (var student in students)
        {
            try
            {
                var coursesCount = student?.Courses?.Count() ?? 0;

                if (coursesCount <= 0)
                    continue;

                foreach (var course in student?.Courses)
                {
                    // For each course, get seances
                    var seances = _context.Seances.Where(s => s.CourseId == course.Id).ToList();

                    foreach (var seance in seances)
                    {
                        presenceList.Add(new Assiduite()
                        {
                            StudentId = student.Id,
                            SeanceId  = seance.Id,

                            Present   = presenceValues[k] == 1  // Rand75()
                        });

                        k++;
                    }
                }

                if (presenceList.Any())
                {
                    _context.Assiduites.AddRange(presenceList);
                    var records = _context.SaveChanges();

                    if (records <= 0)
                        throw new Exception("SaveChanges failed");

                    presenceList.Clear();
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }
    }

    private void AddTasmiis(bool skipIfNotEmpty, int schoolId = 1)
    {
        if (_context.Tasmiis.Any())
        {
            if (skipIfNotEmpty)
                return;
            else
                _context.Database.ExecuteSqlRaw("DELETE FROM Recitations");
        }

        var recitationsCount = SeedConsts.RecitationsPerSeance;  // _context.Students.Count(student => student.SchoolId == schoolId);
        var seancesCount     = _context.Seances.Count();
        var tasmiiList       = new List<Tasmii>();

        for (int student = 1; student <= recitationsCount; student++)
        {
            try
            {
                for (int seance = 1; seance <= seancesCount; seance++)
                {
                    var verseStart = GetRandom(100, 1);
                    var rating     = GetRandom(6, 0);
                    var date       = DateTime.UtcNow.AddDays(GetRandom(60, 1));

                    tasmiiList.Add(new Tasmii()
                    {
                        StudentId = student,
                        SeanceId   = seance,

                        Date       = date,

                        Rating     = rating,
                        Remarques  = rating > 4 ? "Excellent" : (rating > 2 ? "Pass" : "Fail"),

                        Surah      = GetRandom(115, 1),
                        VerseStart = verseStart,
                        VerseEnd   = verseStart + GetRandom(50, 1),

                        Errors     = "[{ Title: 'Error - أ ب', ErrorCodes: 'أ ب', 'coucou les amis': '1' }]",
                    });

                    if (seance % 1000 == 0 && tasmiiList.Any())
                    {
                        _context.Tasmiis.AddRange(tasmiiList);
                        _context.SaveChanges();

                        tasmiiList.Clear();
                    }
                }
            }
            finally
            {
                if (tasmiiList.Any())
                {
                    _context.Tasmiis.AddRange(tasmiiList);
                    _context.SaveChanges();

                    tasmiiList.Clear();
                }
            }
        }
    }

    private void AddMoutouns()
    {
        return;  // new List<Moutoun>();
    }

    private void AddPoems(int parentSchoolId = 1)
    {
        if (_context.Poems.Any())
        {
            return;
        }

        var schoolsCount = parentSchoolId > 0 ? _context.Schools.Count(s => s.Id == parentSchoolId)
                                              : _context.Schools.Count();
        var poems        = new List<Poem>();
        try
        {
            for (int school = 1; school <= schoolsCount; school++)
            {
                for (int i = 0; i < SeedConsts.Poems.Length; i++)
                {
                    poems.Add(new Poem()
                    {
                        SchoolId = school,
                        Title    = SeedConsts.Poems[i],
                        File     = SeedConsts.Poems[i] + ".png"
                    });
                }
            }
        }
        finally
        {
            if (poems.Any())
            {
                _context.Poems.AddRange(poems);
                _context.SaveChanges();
            }
        }
    }

    //private void AddLearningErrors()
    //{
    //    // return new List<RecitationError>();
    //}

    private void AddDocuments()
    {
        return;  // new List<Document>();
    }

    private void AddEvents()
    {
        return;  // new List<Event>();
    }

    private void AddExercises()
    {
        return;  // new List<Exercise>();
    }

    private void AddExerciseSolutions()
    {
        return;  // new List<Solution>();
    }

    private void AddRules()
    {
        if (_context.Rules.Any())
        {
            return;
        }

        var disciplinesCount = _context.Disciplines.Count();
        var rulesList        = new List<Rule>();

        for (int discipline = 1; discipline <= disciplinesCount; discipline++)
        {
            for (int i = 0; i < SeedConsts.Rules.Length; i++)
            {
                rulesList.Add(new Rule()
                {
                    DisciplineId = discipline,
                    Name         = SeedConsts.Rules[i].Key,
                    Description  = SeedConsts.Rules[i].Value
                });
            }
        }

        _context.Rules.AddRange(rulesList);
    }

    private void AddVacances()
    {
        if (_context.Vacances.Any())
        {
            return;
        }
        
        //
    }

    private int Rand50()
    {

        // Next(2) will generate 0 or 1 with equal probability
        return _r.Next(2);
    }

    // Random Function to that returns 1 with 75%
    // probability and 0 with 25% probability using
    // left shift and Bitwise XOR
    private int Rand75()
    {

        // x is one of {0, 1}
        int x = Rand50();

        x = x << 1;

        // x is now one of {00, 10}
        x = x ^ Rand50();

        // x is now one of {00, 01, 10, 11}
        return (x > 0) ? 1 : 0;
    }
}
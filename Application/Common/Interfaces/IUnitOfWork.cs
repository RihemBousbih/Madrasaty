using MadrasatyBackend.Domain.Entities.Users;
using MadrasatyBackend.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MadrasatyBackend.Domain.Entities;
using MadrasatyBackend.Domain.Entities.Users;
using QuranRecitation.Data.Model;

namespace MadrasatyBackend.Application.Common.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {

        IGenericRepository<Moutoun> Moutouns { get; }
        IGenericRepository<MadrasatyBackend.Domain.Entities.Users.Member> Members { get; }
        IGenericRepository<Assiduite> Assiduites { get; }
        IGenericRepository<Discipline> Disciplines { get; }
        IGenericRepository<Vacance> Vacances { get; }
        IGenericRepository<Classroom> Classrooms { get; }
        IGenericRepository<Examen> Examens { get; }
        IGenericRepository<ExamenNote> ExamenNotes { get; }
        IGenericRepository<School> Schools { get; }
        IGenericRepository<Course> Courses { get; }
        IGenericRepository<Seance> Seances { get; }
        IGenericRepository<Recitation> Recitations { get; }
        IGenericRepository<Tasmii> Tasmiis { get; }
        IGenericRepository<Poem> Poems { get; }
        IGenericRepository<Term> Terms { get; }
        IGenericRepository<Student> Students { get; }
        IGenericRepository<Personnel> Personnels { get; }
        IGenericRepository<Teacher> Teachers { get; }
        
        IGenericRepository<Document> Documents { get; }
        IGenericRepository<Event> Events { get; }
        IGenericRepository<MemberState> MemberStates { get; }
        IGenericRepository<Presence> Presences { get; }
        IGenericRepository<RecitationError> RecitationErrors { get; }
        IGenericRepository<Role> Roles { get; }
        IGenericRepository<Rule> Rules { get; }
        IGenericRepository<Stat> Stats { get; }
        IGenericRepository<TimePeriod> TimePeriods { get; }

        IGenericRepository<T> Repository<T>() where T : class;
        Task<int> SaveAsync();




        Task<bool> Save();
    }
}


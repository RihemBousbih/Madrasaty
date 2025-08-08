using AutoMapper.Execution;
using MadrasatyBackend.Application.Common.Interfaces;
using MadrasatyBackend.Domain.Entities;
using MadrasatyBackend.Domain.Entities.Users;
using MadrasatyBackend.Infrastructure.Persistence;
using MadrasatyBackend.Infrastructure.UnitOfWork;
using QuranRecitation.Data.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MadrasatyBackend.Infrastructure.UnitOfWorks
{
    public class UnitOfWorkss : IUnitOfWork

    {
        private readonly MadrasatyBackendDbContext _context;

        // Cache pour stocker les instances de GenericRepository<T> créées dynamiquement
        private readonly Dictionary<Type, object> _repositories = new();









        public IGenericRepository<Moutoun> Moutouns { get; }
        public IGenericRepository<Assiduite> Assiduites { get; }
        public IGenericRepository<Discipline> Disciplines { get; }
        public IGenericRepository<Vacance> Vacances { get; }
        public IGenericRepository<Classroom> Classrooms { get; }
        public IGenericRepository<School> Schools { get; private set; }
        public IGenericRepository<Course> Courses { get; }
        public IGenericRepository<Seance> Seances { get; }
        public IGenericRepository<Recitation> Recitations { get; }
        public IGenericRepository<Examen> Examens { get; }
        public IGenericRepository<ExamenNote> ExamenNotes { get; }
        public IGenericRepository<Tasmii> Tasmiis { get; }
        public IGenericRepository<Poem> Poems { get; }
        public IGenericRepository<Term> Terms { get; }
        public IGenericRepository<Student> Students { get; }
        public IGenericRepository<Personnel> Personnels { get; }
        public IGenericRepository<Teacher> Teachers { get; }
        public IGenericRepository<Document> Documents { get; }
        public IGenericRepository<Event> Events { get; }
        public IGenericRepository<MemberState> MemberStates { get; }
        public IGenericRepository<Presence> Presences { get; }
        public IGenericRepository<RecitationError> RecitationErrors { get; }
        public IGenericRepository<Role> Roles { get; }
        public IGenericRepository<MadrasatyBackend.Domain.Entities.Rule> Rules { get; }
        public IGenericRepository<MadrasatyBackend.Domain.Entities.Users.Member> Members { get; }

        public IGenericRepository<Stat> Stats { get; }
        public IGenericRepository<TimePeriod> TimePeriods { get; }



        public UnitOfWorkss(
                MadrasatyBackendDbContext context,


                IGenericRepository<Assiduite> assiduites,
                IGenericRepository<Discipline> disciplines,
                IGenericRepository<Vacance> vacances,
                IGenericRepository<Classroom> classrooms,
                IGenericRepository<School> schools,
                IGenericRepository<Examen> examens,
                IGenericRepository<ExamenNote> examNotes,
                IGenericRepository<Course> courses,
                IGenericRepository<Seance> seances,
                IGenericRepository<Recitation> recitations,
                IGenericRepository<Tasmii> tasmii,
                IGenericRepository<Moutoun> moutouns,
                IGenericRepository<Poem> poems,
                IGenericRepository<Term> terms,
               
                IGenericRepository<Document> documents ,
                IGenericRepository<Event> events,
                IGenericRepository<MemberState> memberStates,
                IGenericRepository<Presence> presences,
                IGenericRepository<RecitationError> recitationErrors,
                IGenericRepository<Role> roles,
                IGenericRepository<MadrasatyBackend.Domain.Entities.Rule> rules ,
                IGenericRepository<Stat> stats,
                IGenericRepository<TimePeriod> timePeriods ,
                IGenericRepository<MadrasatyBackend.Domain.Entities.Users.Member> members,




                IGenericRepository<Parent> parents,
                 IGenericRepository<Student> students,
                IGenericRepository<Personnel> personnel,
                IGenericRepository<Teacher> teachers








            )
        {
            _context = context;

            Schools = schools;
            Courses = courses;
            Seances = seances;
            Recitations = recitations;
            Tasmiis = tasmii;
            Moutouns = moutouns;
            Examens = examens;
            Assiduites = assiduites;
            Classrooms = classrooms;
            Vacances = vacances;
            Disciplines = disciplines;
            Poems = poems;

            Terms = terms;
            Personnels = personnel;
            Teachers = teachers;
            Students = students;
            ExamenNotes = examNotes;


            Documents = documents;
            Events = events;
            MemberStates = memberStates;
            Presences = presences;
            RecitationErrors = recitationErrors;
            Roles = roles;
            Rules = rules;
            Stats = stats;
            TimePeriods = timePeriods;

            Members = members;

        }

        public async Task<bool> Save()
        {
            return (await _context.SaveChangesAsync()) > 0;
        }

        // Méthode SaveAsync pour sauvegarder les changements de manière asynchrone
        public async Task<int> SaveAsync()
        {
            return await _context.SaveChangesAsync();
        }


        #region Dispose Code

        private bool disposed = false;

        protected virtual void Dispose(bool disposing)
        {
            if (!this.disposed)
            {
                if (disposing)
                {
                    _context.Dispose();
                }
            }
            this.disposed = true;
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
        // Méthode générique pour obtenir un repository de n'importe quel type d'entité T
        public IGenericRepository<T> Repository<T>() where T : class
        {
            var type = typeof(T);

            // Vérifie si le repository pour ce type a déjà été créé
            if (!_repositories.ContainsKey(type))
            {
                // Crée une nouvelle instance de GenericRepository<T> et l'ajoute au cache
                var repositoryInstance = new GenericRepository<T>(_context);
                _repositories.Add(type, repositoryInstance);
            }

            // Retourne l'instance existante du repository
            return (IGenericRepository<T>)_repositories[type];
        }


        #endregion Dispose Code
    }
}

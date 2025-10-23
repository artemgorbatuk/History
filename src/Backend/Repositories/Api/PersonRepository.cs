using Microsoft.EntityFrameworkCore;
using Datasources.Models;
using Datasources.Contexts;

namespace Repositories.Api
{
    public interface IPersonRepository
    {
        Task<Person> CreateAsync(Person model);
        Task<Person> UpdateAsync(Person model);
        Task<bool> DeleteAsync(int id);
        Person GetNew();
        Task<Person?> GetSingleorDefaultAsync(int id);
        Task<IEnumerable<Person>> GetListAsync();
    }

    public class PersonRepository : IPersonRepository
    {
        private readonly DbContextHistory _context;

        public PersonRepository(DbContextHistory context)
        {
            _context = context;
        }

        public async Task<Person> CreateAsync(Person model)
        {
            if (model == null)
                throw new ArgumentNullException(nameof(model));

            _context.Persons.Add(model);
            await _context.SaveChangesAsync();
            return model;
        }

        public async Task<Person> UpdateAsync(Person model)
        {
            _context.Persons.Update(model);
            await _context.SaveChangesAsync();
            return model;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var model = await _context.Persons.FindAsync(id);
            if (model == null)
                return false;

            _context.Persons.Remove(model);
            await _context.SaveChangesAsync();
            return true;
        }

        public Person GetNew()
        {
            return new Person();
        }

        public async Task<Person?> GetSingleorDefaultAsync(int id)
        {
            return await _context.Persons
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<IEnumerable<Person>> GetListAsync()
        {
            return await _context.Persons
                .AsNoTracking()
                .ToListAsync();
        }

    }
}

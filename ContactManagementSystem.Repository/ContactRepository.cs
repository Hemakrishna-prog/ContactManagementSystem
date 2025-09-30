using ContactManagementSystem.Repository;
using ContactManagementSystem.Repository.Models;
using Microsoft.EntityFrameworkCore;


namespace ContactManagementSystem.Repositories
{
    public class ContactRepository : IContactRepository
    {
        private readonly AppDbContext _context;

        public ContactRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Contact>> GetAllAsync()
        {
            return await _context.Contact.ToListAsync();
        }

        public async Task<Contact?> GetByEmailAsync(string email)
        {
            return await _context.Contact.FindAsync(email);
        }

        public async Task AddAsync(Contact contact)
        {
            _context.Contact.Add(contact);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Contact contact)
        {
            _context.Contact.Update(contact);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(string email)
        {
            var contact = await _context.Contact.FindAsync(email);
            if (contact != null)
            {
                _context.Contact.Remove(contact);
                await _context.SaveChangesAsync();
            }
        }
    }
}

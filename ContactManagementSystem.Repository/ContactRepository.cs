using ContactManagementSystem.Repository.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ContactManagementSystem.Repository
{
    public class ContactRepository : IContactRepository
    {
        private readonly AppDbContext _context;

        public ContactRepository(AppDbContext context)
        {
            _context = context;
        }

        // Pagination
        public async Task<(IEnumerable<Contact>, int)> GetPaginatedContactsAsync(int pageNumber, int pageSize)
        {
            var totalCount = await _context.Contact.CountAsync();

            var contacts = await _context.Contact
                .OrderBy(c => c.Email)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (contacts, totalCount);
        }

        // Get by email
        public async Task<Contact?> GetByEmailAsync(string email)
        {
            return await _context.Contact.FirstOrDefaultAsync(c => c.Email == email);
        }

        // Add
        public async Task AddAsync(Contact contact)
        {
            _context.Contact.Add(contact);
            await _context.SaveChangesAsync();
        }

        // Update
        public async Task UpdateAsync(Contact contact)
        {
            _context.Contact.Update(contact);
            await _context.SaveChangesAsync();
        }

        // Delete
        public async Task DeleteAsync(string email)
        {
            var contact = await _context.Contact.FirstOrDefaultAsync(c => c.Email == email);
            if (contact != null)
            {
                _context.Contact.Remove(contact);
                await _context.SaveChangesAsync();
            }
        }

        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}

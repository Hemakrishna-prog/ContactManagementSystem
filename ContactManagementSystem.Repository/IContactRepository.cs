using ContactManagementSystem.Repository.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContactManagementSystem.Repository
{
    public interface IContactRepository
    {
        Task<Contact?> GetByEmailAsync(string email);
        Task AddAsync(Contact contact);
        Task UpdateAsync(Contact contact);
        Task DeleteAsync(string email);

        Task<(IEnumerable<Contact>, int)> GetPaginatedContactsAsync(int pageNumber, int pageSize);

        Task SaveAsync();


    }
}

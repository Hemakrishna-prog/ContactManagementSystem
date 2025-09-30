using ContactManagementSystem.Dto;  
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContactManagementSystem.Service
{
    public interface IContactService
    {
        Task<IEnumerable<ContactDto>> GetAllContactsAsync();
        Task<ContactDto?> GetContactByEmailAsync(string email);
        Task AddContactAsync(ContactDto contact);
        Task UpdateContactAsync(ContactDto contact);
        Task DeleteContactAsync(string email);
    }
}

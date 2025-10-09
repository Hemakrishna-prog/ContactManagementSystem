using ContactManagementSystem.Dto;
using System.Threading.Tasks;

namespace ContactManagementSystem.Service
{
    public interface IContactService
    {
        Task<ContactDto?> GetContactByEmailAsync(string email);

        Task AddContactAsync(ContactDto contactDto, string performedBy);
        Task UpdateContactAsync(ContactDto contactDto, string performedBy);
        Task DeleteContactAsync(string email, string performedBy);

        Task<PaginationResult<ContactDto>> GetPaginatedContactsAsync(int pageNumber, int pageSize);
    }
}

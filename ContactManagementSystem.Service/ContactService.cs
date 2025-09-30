using ContactManagementSystem.Repositories;
using ContactManagementSystem.Repository;
using ContactManagementSystem.Repository.Models;
using ContactManagementSystem.Service;
using ContactManagementSystem.Dto;

namespace ContactManagementSystem.Services
{
    public class ContactService : IContactService
    {
        private readonly IContactRepository _repository;

        public ContactService(IContactRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<ContactDto>> GetAllContactsAsync()
        {
            var contacts = await _repository.GetAllAsync();
            return contacts.Select(MapToDto);
        }

        public async Task<ContactDto?> GetContactByEmailAsync(string email)
        {
            var contact = await _repository.GetByEmailAsync(email);
            return contact == null ? null : MapToDto(contact);
        }

        public async Task AddContactAsync(ContactDto contactDto)
        {
            var contact = MapToEntity(contactDto);
            await _repository.AddAsync(contact);
        }

        public async Task UpdateContactAsync(ContactDto contactDto)
        {
            var contact = MapToEntity(contactDto);
            await _repository.UpdateAsync(contact);
        }

        public async Task DeleteContactAsync(string email)
        {
            await _repository.DeleteAsync(email);
        }

         private static ContactDto MapToDto(Contact contact)
        {
            return new ContactDto
            {
                Name = contact.Name,
                Email = contact.Email,
                Phone = contact.Phone,
                Address = contact.Address
            };
        }

        private static Contact MapToEntity(ContactDto dto)
        {
            return new Contact
            {
                Name = dto.Name,
                Email = dto.Email,
                Phone = dto.Phone,
                Address = dto.Address
            };
        }
    }
}

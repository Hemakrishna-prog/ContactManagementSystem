using ContactManagementSystem.Dto;
using ContactManagementSystem.Repository;
using ContactManagementSystem.Repository.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ContactManagementSystem.Service
{
    public class ContactService : IContactService
    {
        private readonly IContactRepository _repository;
        private readonly IAuditEventService _auditEventService;

        public ContactService(IContactRepository repository, IAuditEventService auditEventService)
        {
            _repository = repository;
            _auditEventService = auditEventService;
        }

        // Get contact by email
        public async Task<ContactDto?> GetContactByEmailAsync(string email)
        {
            var contact = await _repository.GetByEmailAsync(email);
            return contact == null ? null : MapToDto(contact);
        }

        // Add new contact with audit info
        public async Task AddContactAsync(ContactDto contactDto, string performedBy)
        {
            var contact = MapToEntity(contactDto);
            await _repository.AddAsync(contact);
            await _repository.SaveAsync();

            // Log who created the contact
            await _auditEventService.LogEventAsync(contact.Email, "CREATE", performedBy);
        }

        // Update existing contact with audit info
        public async Task UpdateContactAsync(ContactDto contactDto, string performedBy)
        {
            var existingContact = await _repository.GetByEmailAsync(contactDto.Email);
            if (existingContact == null)
                throw new KeyNotFoundException($"Contact with email {contactDto.Email} not found.");

            existingContact.Name = contactDto.Name;
            existingContact.Phone = contactDto.Phone;
            existingContact.Address = contactDto.Address;

            await _repository.UpdateAsync(existingContact);
            await _repository.SaveAsync();

            // Log who updated the contact
            await _auditEventService.LogEventAsync(contactDto.Email, "UPDATE", performedBy);
        }

        // Delete contact with audit info
        public async Task DeleteContactAsync(string email, string performedBy)
        {
            await _repository.DeleteAsync(email);
            await _repository.SaveAsync();

            // Log who deleted the contact
            await _auditEventService.LogEventAsync(email, "DELETE", performedBy);
        }

        // Pagination
        public async Task<PaginationResult<ContactDto>> GetPaginatedContactsAsync(int pageNumber, int pageSize)
        {
            var (contacts, totalCount) = await _repository.GetPaginatedContactsAsync(pageNumber, pageSize);

            return new PaginationResult<ContactDto>
            {
                Items = contacts.Select(MapToDto),
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }

        // Map entity to DTO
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

        // Map DTO to entity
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

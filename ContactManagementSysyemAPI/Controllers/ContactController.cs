using ContactManagementSystem.Dto;
using ContactManagementSystem.Repository.Models;
using ContactManagementSystem.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace ContactManagementSystem.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ContactsController : ControllerBase
    {
        private readonly IContactService _service;

        public ContactsController(IContactService service)
        {
            _service = service;
        }

        // GET: api/contacts/{email}
        [HttpGet("{email}")]
        public async Task<IActionResult> GetByEmail(string email)
        {
            var contact = await _service.GetContactByEmailAsync(email);
            if (contact == null) return NotFound();
            return Ok(contact);
        }

        // POST: api/contacts
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ContactDto contact)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var performedBy = User.Identity?.Name ?? "unknown@example.com";
            await _service.AddContactAsync(contact, performedBy);

            return CreatedAtAction(nameof(GetByEmail), new { email = contact.Email }, contact);
        }

        // PUT: api/contacts/{email}
        [HttpPut("{email}")]
        public async Task<IActionResult> Update(string email, [FromBody] ContactDto updatedContact)
        {
            if (email != updatedContact.Email)
                return BadRequest("Email mismatch");

            var existingContact = await _service.GetContactByEmailAsync(email);
            if (existingContact == null) return NotFound();

            var performedBy = User.Identity?.Name ?? "unknown@example.com";
            await _service.UpdateContactAsync(updatedContact, performedBy);

            return NoContent();
        }

        // DELETE: api/contacts/{email}
        [HttpDelete("{email}")]
        public async Task<IActionResult> Delete(string email)
        {
            var existingContact = await _service.GetContactByEmailAsync(email);
            if (existingContact == null) return NotFound();

            var performedBy = User.Identity?.Name ?? "unknown@example.com";
            await _service.DeleteContactAsync(email, performedBy);

            return NoContent();
        }

        // GET: api/contacts/paged
        [HttpGet("paged")]
        public async Task<ActionResult<PaginationResult<ContactDto>>> GetPaginated(
            int pageNumber = 1,
            int pageSize = 10)
        {
            var result = await _service.GetPaginatedContactsAsync(pageNumber, pageSize);
            return Ok(result);
        }
    }
}

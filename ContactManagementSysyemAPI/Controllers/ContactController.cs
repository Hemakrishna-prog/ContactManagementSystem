using ContactManagementSystem.Dto;
using ContactManagementSystem.DTOs;
using ContactManagementSystem.Repository.Models;
using ContactManagementSystem.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ContactManagementSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]   
    public class ContactsController : ControllerBase
    {
        private readonly IContactService _service;

        public ContactsController(IContactService service)
        {
            _service = service;
        }

        // GET: api/contacts
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var contacts = await _service.GetAllContactsAsync();
            return Ok(contacts);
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

            await _service.AddContactAsync(contact);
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

            await _service.UpdateContactAsync(updatedContact);
            return NoContent();
        }

        // DELETE: api/contacts/{email}
        [HttpDelete("{email}")]
        public async Task<IActionResult> Delete(string email)
        {
            var existingContact = await _service.GetContactByEmailAsync(email);
            if (existingContact == null) return NotFound();

            await _service.DeleteContactAsync(email);
            return NoContent();
        }
    }
}

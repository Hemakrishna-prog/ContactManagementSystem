 using ContactManagementSystem.Repository.Models;
using ContactManagementSystem.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ContactManagementSystem.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class AuditController : ControllerBase
    {
        private readonly IAuditEventService _auditService;

        public AuditController(IAuditEventService auditService)
        {
            _auditService = auditService;
        }

        // GET: api/audit
        [HttpGet]
        public async Task<ActionResult<IEnumerable<AuditEvent>>> GetAll()
        {
            var audits = await _auditService.GetAllAsync();
            return Ok(audits);
        }

        // GET: api/audit/email/{email}
        [HttpGet("email/{email}")]
        public async Task<ActionResult<IEnumerable<AuditEvent>>> GetByEmail(string email)
        {
            var audits = await _auditService.GetByEmailAsync(email);
            if (audits == null || !audits.Any())
                return NotFound($"No audit logs found for email: {email}");

            return Ok(audits);
        }

        // GET: api/audit/action/{action}
        [HttpGet("action/{action}")]
        public async Task<ActionResult<IEnumerable<AuditEvent>>> GetByAction(string action)
        {
            var audits = await _auditService.GetByActionAsync(action);
            if (audits == null || !audits.Any())
                return NotFound($"No audit logs found for action: {action}");

            return Ok(audits);
        }
    }
}

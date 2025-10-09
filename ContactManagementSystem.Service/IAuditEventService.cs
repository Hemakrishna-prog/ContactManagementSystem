using ContactManagementSystem.Repository.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ContactManagementSystem.Service
{
    public interface IAuditEventService
    {
        Task LogEventAsync(string email, string action, string performedBy);
        Task<IEnumerable<AuditEvent>> GetAllAsync();
        Task<IEnumerable<AuditEvent>> GetByEmailAsync(string email);
        Task<IEnumerable<AuditEvent>> GetByActionAsync(string action);
    }
}

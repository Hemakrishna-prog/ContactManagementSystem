using ContactManagementSystem.Repository;
using ContactManagementSystem.Repository.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ContactManagementSystem.Service
{
    public class AuditEventService : IAuditEventService
    {
        private readonly AppDbContext _context;

        public AuditEventService(AppDbContext context)
        {
            _context = context;
        }

        public async Task LogEventAsync(string email, string action, string performedBy)
        {
            var existingAudit = await _context.AuditEvents.FindAsync(email);

            if (existingAudit != null)
            {
                existingAudit.Action = action;
                existingAudit.AppName = "Contact API";
                existingAudit.LoggedTime = DateTime.UtcNow;
                existingAudit.PerformedBy = performedBy;

                _context.AuditEvents.Update(existingAudit);
            }
            else
            {
                var audit = new AuditEvent
                {
                    Email = email,
                    Action = action,
                    AppName = "Contact API",
                    LoggedTime = DateTime.UtcNow,
                    PerformedBy = performedBy
                };

                await _context.AuditEvents.AddAsync(audit);
            }

            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<AuditEvent>> GetAllAsync()
        {
            return await _context.AuditEvents.ToListAsync();
        }

        public async Task<IEnumerable<AuditEvent>> GetByEmailAsync(string email)
        {
            return await _context.AuditEvents
                .Where(a => a.Email == email)   
                .ToListAsync();
        }

        public async Task<IEnumerable<AuditEvent>> GetByActionAsync(string action)
        {
            return await _context.AuditEvents
                .Where(a => a.Action == action)
                .ToListAsync();
        }
    }
}

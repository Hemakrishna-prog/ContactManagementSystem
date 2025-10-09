using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContactManagementSystem.Repository.Models
{
    public class AuditEvent
    {
        [Key]
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;  

        [Required]
        [MaxLength(50)]
        public string Action { get; set; } = string.Empty;  

        [Required]
        [MaxLength(100)]
        public string AppName { get; set; } = "Contact API";  

        public DateTime LoggedTime { get; set; } = DateTime.UtcNow;

        public string PerformedBy { get; set; }

    }
}

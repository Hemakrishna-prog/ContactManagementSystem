using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ContactManagementSystem.Repository.Models
{
    public class Contact
    {
        public string Name { get; set; } = string.Empty;

        [Key]
        public string Email { get; set; } = string.Empty;
     
        public string Phone { get; set; } = string.Empty;
    
        public string Address { get; set; } = string.Empty;

    }
}

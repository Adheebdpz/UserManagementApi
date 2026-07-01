using System.ComponentModel.DataAnnotations;

namespace UserManagement.Models
{
    public class UpdateUserDto
    {
        
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        
        [EmailAddress]
        public required string Email { get; set; }
        public required string Phone { get; set; }
    }
}

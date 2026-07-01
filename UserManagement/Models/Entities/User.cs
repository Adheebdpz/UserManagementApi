using System.ComponentModel.DataAnnotations;

namespace UserManagement.Models.Entities
{
    public class User
    {
        public int Id { get; set; }
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        
        [EmailAddress]
        public required string Email { get; set; }
        public required string Phone { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}

namespace UserManagement.Models
{
    public class AddUserDto
    {
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public required string Email { get; set; }
        public required string Phone { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}

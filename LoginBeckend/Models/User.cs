namespace LoginBeckend.Models
{
    public class User
    {
        public int Id { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Username { get; set; }
        public int Age { get; set; } = 0;
        public string? Email { get; set; }
        public string? Password { get; set; }

    }
}

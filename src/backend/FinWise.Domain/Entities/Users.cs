namespace FinWise.Domain.Entities
{
    public class Users
    {
        public Guid Id { get; private set; } = Guid.CreateVersion7();
        public string Name { get; private set; } = string.Empty;
        public string Email { get; private set; } = string.Empty;
        public string Password { get; private set; } = string.Empty;
        public bool IsActive { get; private set; } = true;

    }
}

namespace EventEaseApp.Services
{
    public class UserSessionService
    {
        public string? UserName { get; set; }
        public string? UserEmail { get; set; }
        public List<int> RegisteredEvents { get; set; } = new();
    }
}

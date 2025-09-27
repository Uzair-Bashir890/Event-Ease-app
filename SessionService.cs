namespace MyBlazorApp.Services
{
    public class SessionService
    {
        public bool IsRegistered { get; set; }
        public string? RegisteredName { get; set; }
        public string? RegisteredEmail { get; set; }
        public string? SelectedEvent { get; set; }
    }
}

namespace MyBlazorApp.Services
{
    public class AttendanceTrackerService
    {
        private readonly HashSet<string> attendedEvents = new();

        public void MarkAttendance(string eventName)
        {
            if (!string.IsNullOrWhiteSpace(eventName))
                attendedEvents.Add(eventName);
        }

        public bool HasAttended(string eventName)
        {
            return attendedEvents.Contains(eventName);
        }

        public IEnumerable<string> GetAttendedEvents() => attendedEvents;
    }
}

using System.Net.Sockets;

namespace EventManagementSystem.Models
{
    public class Event
    {
        public int Id { get; set; }
        public string EventName { get; set; }
        public DateTime EventDate { get; set; }

        public List<Ticket> Tickets { get; set; }
    }
}

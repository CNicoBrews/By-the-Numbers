using ByTheNumbers.Domain.Models;

namespace ByTheNumbers.Domain.Interfaces.Repositories;

public interface ISportEventRepository
{
    Task SaveEventsAsync(List<SportEvent> events);
    Task<List<SportEvent>> GetEventsBySportAsync(string sport);
}

namespace ByTheNumbers.Domain.Interfaces.Messaging;

public interface IEventPublisher
{
    Task PublishAsync<T>(string topic, T @event) where T : class;
}

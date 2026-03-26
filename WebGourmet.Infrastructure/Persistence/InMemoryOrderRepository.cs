using WebGourmet.Application.Abstractions.Persistence;
using WebGourmet.Domain.Entities;

namespace WebGourmet.Infrastructure.Persistence;

internal sealed class InMemoryOrderRepository(InMemoryDataStore dataStore) : IOrderRepository
{
    public Task AddAsync(Order order, CancellationToken cancellationToken)
    {
        dataStore.Orders[order.Id] = order;
        return Task.CompletedTask;
    }
}

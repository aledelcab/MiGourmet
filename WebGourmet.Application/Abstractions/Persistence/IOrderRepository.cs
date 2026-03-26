using WebGourmet.Domain.Entities;

namespace WebGourmet.Application.Abstractions.Persistence;

public interface IOrderRepository
{
    Task AddAsync(Order order, CancellationToken cancellationToken);
}

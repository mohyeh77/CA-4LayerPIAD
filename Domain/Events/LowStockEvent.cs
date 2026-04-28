using Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Events;
// we should create an Event Handler in Application layer
// take this
/*
 * public class LowStockEventHandler: INotificationHandler<LowStockEvent>
 * {
 *  public Task Handle(LowStockEvent notification, CancellationToken ct)
 *  {
 *  // Example: log, nofity buyer, or update  inventory system
 *  Console.WriteLine($"Stock low for {notification.Id}: {notification.stockQuantity}");
 *  return Task.CompletedTask;
 *  }
 * }
 */
public record LowStockEvent(Guid Id, int stockQuantity) : IDomainEvent
{
    public DateTime OccurredOn => throw new NotImplementedException();
}
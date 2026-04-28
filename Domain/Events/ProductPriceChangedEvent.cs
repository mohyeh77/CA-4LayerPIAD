
public record ProductPriceChangedEvent(Guid ProductId, decimal NewPrice);// : INotification; // استخدام MediatR Marker

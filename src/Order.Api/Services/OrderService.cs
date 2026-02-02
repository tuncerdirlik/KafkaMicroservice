using Order.Api.Dtos;
using Order.Api.Events;

namespace Order.Api.Services
{
    public class OrderService : IOrderService
    {
        private readonly IBus _bus;

        public OrderService(IBus bus)
        {
            _bus = bus;
        }

        public async Task<bool> CreateAsync(OrderCreateRequestDto request)
        {
            var orderCode = Guid.NewGuid().ToString();
            var orderCreatedEvent = new OrderCreatedEvent(orderCode, request.UserId, request.TotalPrice);

            return await _bus.PublishAsync(orderCode, orderCreatedEvent, BusConstants.OrderCreatedEvenTopicName);
        }
    }
}

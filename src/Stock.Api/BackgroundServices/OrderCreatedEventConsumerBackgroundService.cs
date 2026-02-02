using Confluent.Kafka;
using Stock.Api.Events;
using Stock.Api.Services;

namespace Stock.Api.BackgroundServices
{
    public class OrderCreatedEventConsumerBackgroundService : BackgroundService
    {
        private readonly IBus _bus;

        public OrderCreatedEventConsumerBackgroundService(IBus bus)
        {
            _bus = bus;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var consumer = new ConsumerBuilder<string, OrderCreatedEvent>(_bus.GetConsumerConfig(BusConstants.OrderCreatedEvenGroupId))
                .SetValueDeserializer(new CustomValueDeserializer<OrderCreatedEvent>())
                .Build();

            consumer.Subscribe(BusConstants.OrderCreatedEvenTopicName);

            while (!stoppingToken.IsCancellationRequested)
            {
                var consumeResult = consumer.Consume(millisecondsTimeout: 5000);
                if (consumeResult != null)
                {
                    try
                    {
                        var orderCreatedEvent = consumeResult.Message.Value;
                        Console.WriteLine($"Received OrderCreatedEvent: OrderCode={orderCreatedEvent.OrderCode}, UserId={orderCreatedEvent.UserId}, TotalPrice={orderCreatedEvent.TotalPrice}");

                        consumer.Commit(consumeResult);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error occurred: {ex.Message}");
                        throw;
                    }
                }
            }
        }
    }
}

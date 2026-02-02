using Order.Api.Services;

namespace Order.Api.ExtensionMethods
{
    public static class BusExtension
    {
        public static async Task CreateTopicOrQueuesAsync(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var bus = scope.ServiceProvider.GetRequiredService<IBus>();
            await bus.CreateTopicOrQueueAsync([BusConstants.OrderCreatedEvenTopicName]);
        }
    }
}

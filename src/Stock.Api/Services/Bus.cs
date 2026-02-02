using Confluent.Kafka;

namespace Stock.Api.Services
{
    public class Bus : IBus
    {
        private readonly IConfiguration _configuration;

        public Bus(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public ConsumerConfig GetConsumerConfig(string groupId)
        {
            return new ConsumerConfig()
            {
                BootstrapServers = _configuration["BusSettings:Kafka:BootstrapServers"],
                GroupId = groupId,
                AutoOffsetReset = AutoOffsetReset.Earliest,
                EnableAutoCommit = true
            };
        }

    }
}

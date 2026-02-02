using Confluent.Kafka;
using Confluent.Kafka.Admin;
using Order.Api.Events;

namespace Order.Api.Services
{
    public class Bus: IBus
    {
        private readonly IConfiguration _configuration;
        private readonly ProducerConfig _config;
        private readonly ILogger<Bus> _logger;

        public Bus(IConfiguration configuration, ILogger<Bus> logger)
        {
            _configuration = configuration;
            _logger = logger;

            _config = new ProducerConfig
            {
                BootstrapServers = _configuration["BusSettings:Kafka:BootstrapServers"],
                Acks = Acks.All,
                MessageTimeoutMs = 6000,
                AllowAutoCreateTopics = true
            };
           
        }

        public async Task<bool> PublishAsync<T1, T2>(T1 key, T2 value, string topicOrQueueName)
        {
            using var producer = new ProducerBuilder<T1, T2>(_config)
                .SetKeySerializer(new CustomKeySerializer<T1>())
                .SetValueSerializer(new CustomValueSerializer<T2>())
                .Build();

            var message = new Message<T1, T2>()
            {
                Key = key,
                Value = value
            };

            var result = await producer.ProduceAsync(topicOrQueueName, message);

            return result.Status == PersistenceStatus.Persisted;
        }

        public async Task CreateTopicOrQueueAsync(List<string> topicOrQueueNameList)
        {
            using var adminClient = new AdminClientBuilder(new AdminClientConfig
            {
                BootstrapServers = _configuration["BusSettings:Kafka:BootstrapServers"]
            }).Build();

            try
            {
                foreach (var item in topicOrQueueNameList)
                {
                    await adminClient.CreateTopicsAsync(new[]
                    {
                        new TopicSpecification
                        {
                            Name = item,
                            NumPartitions = 6,
                            ReplicationFactor = 1
                        }
                    });

                    _logger.LogInformation("Topic {TopicName} created.", item);
                }

            }
            catch (Exception ex)
            {
                _logger.LogInformation(ex, "Error creating topic: {ErrorMessage}", ex.Message);
                //throw;
            }
        }
    }
}

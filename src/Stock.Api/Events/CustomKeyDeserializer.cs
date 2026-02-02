using Confluent.Kafka;
using System.Text;

namespace Stock.Api.Events
{
    public class CustomKeyDeserializer<T> : IDeserializer<T>
    {
        public T Deserialize(ReadOnlySpan<byte> data, bool isNull, SerializationContext context)
        {
            var jsonString = Encoding.UTF8.GetString(data);
            return System.Text.Json.JsonSerializer.Deserialize<T>(jsonString)!;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Confluent.Kafka;
using IronGridProducer.Models;

namespace IronGridProducer.Services
{
    public class KafkaProducerService
    {
        private readonly IProducer<Null, string> _producer;

        public KafkaProducerService(string bootstrapServer)
        {
            var config = new ProducerConfig
            {
                BootstrapServers = bootstrapServer,
            };

            _producer = new ProducerBuilder<Null, string>(config).Build();
        }

        public async Task<DeliveryResult<Null, string>> SendAsync(AssetLive jsonMessage, string topicName)
        {
            var message = new Message<Null, string>
            {
                Value = JsonSerializer.Serialize(jsonMessage)
            };

            return await _producer.ProduceAsync(topicName, message);
        }

        public void Dispose()
        {
            _producer.Flush(TimeSpan.FromSeconds(5));
            _producer.Dispose();
        }
    }
}
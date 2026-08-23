using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Confluent.Kafka;

namespace IronGridProducer.Services
{
    public class KafkaProducerService
    {
        private readonly IProducer<Null, string> _producer;
    }
}
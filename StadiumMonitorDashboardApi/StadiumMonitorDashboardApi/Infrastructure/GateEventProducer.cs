/*INORDER TO MAKE IT FULLY EVENT DRIVEN - USE THE BELOW KAFKA PRODUCER TO POST THE MESSAGES TO THE KAKFA TOPIC AND WHERE IT WILL BE CONSUMED BY THE CONSUMER AND INSERTED TO DB*/

namespace StadiumMonitorDashboardApi.Infrastructure
{
    public class GateEventProducer : IGateEventProducer
    {
        /*private readonly IProducer<string, string> _producer;

        public GateEventProducer()
        {
            var config = new ProducerConfig
            {
                BootstrapServers = "localhost:9092"
            };

            _producer = new ProducerBuilder<string, string>(config).Build();
        }

        public Task PublishAsync<T>(string topic, T message)
        {
            var value = JsonSerializer.Serialize(message);

            _producer.Produce(topic, new Message<string, string>
            {
                Key = Guid.NewGuid().ToString(),
                Value = value
            });

            return Task.CompletedTask; 
        }*/
    }

}

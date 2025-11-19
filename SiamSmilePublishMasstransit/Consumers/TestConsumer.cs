using MassTransit;

namespace SiamSmilePublishMasstransit.Consumers
{
    // Simple message contract used by this consumer.
    public record TestMessage(Guid Id, string Text, DateTime Timestamp);

    public class TestConsumer : IConsumer<TestMessage>
    {
        private readonly ILogger<TestConsumer> _logger;

        public TestConsumer(ILogger<TestConsumer> logger)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task Consume(ConsumeContext<TestMessage> context)
        {
            var message = context.Message;

            _logger.LogInformation("TestConsumer received message: Id={Id}, Text={Text}, Timestamp={Timestamp}",
                message.Id, message.Text, message.Timestamp);

            // TODO: Insert business logic here (e.g., validate, persist, call services, publish other events)
            // Example placeholder (non-blocking):

            await Task.CompletedTask;
        }
    }
}

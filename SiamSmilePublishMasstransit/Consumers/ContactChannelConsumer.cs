using MassTransit;

using SmileSDataCenterV2.Contracts;

namespace SiamSmilePublishMasstransit.Consumers
{

    /// <summary>
    /// Consumer for processing ContactChannel messages.
    /// </summary>
    public class ContactChannelConsumer : IConsumer<ContactChannel>
    {
        /// <summary>
        /// Consumes the ContactChannel message.
        /// </summary>
        /// <param name="context">The consume context containing the ContactChannel message.</param>
        /// <returns>A task that represents the asynchronous operation.</returns>
        public async Task Consume(ConsumeContext<ContactChannel> context)
        {
            // Implement the logic to handle the consumed message here
            var message = context.Message;
            // Example: Log or process the ContactChannel message
            //await Task.CompletedTask;
        }
    }

}

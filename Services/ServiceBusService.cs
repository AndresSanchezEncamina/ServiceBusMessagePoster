using Azure.Messaging.ServiceBus;
using Newtonsoft.Json;

namespace ServiceBusMessagePoster.Services
{
    /// <summary>
    /// Service for handling Azure Service Bus operations.
    /// </summary>
    public interface IServiceBusService
    {
        /// <summary>
        /// Sends a message to the specified Service Bus queue.
        /// </summary>
        /// <param name="queueName">The name of the queue</param>
        /// <param name="message">The message content</param>
        /// <returns>A task representing the asynchronous operation</returns>
        Task SendMessageAsync(string queueName, object message);
    }

    public class ServiceBusService : IServiceBusService
    {
        private readonly ServiceBusClient _serviceBusClient;
        private readonly ILogger<ServiceBusService> _logger;

        public ServiceBusService(ServiceBusClient serviceBusClient, ILogger<ServiceBusService> logger)
        {
            _serviceBusClient = serviceBusClient;
            _logger = logger;
        }

        public async Task SendMessageAsync(string queueName, object message)
        {
            try
            {
                var sender = _serviceBusClient.CreateSender(queueName);

                var messageJson = JsonConvert.SerializeObject(message);
                var serviceBusMessage = new ServiceBusMessage(messageJson);

                _logger.LogInformation("Sending message to Service Bus queue {QueueName}", queueName);

                await sender.SendMessageAsync(serviceBusMessage);

                _logger.LogInformation("Message sent successfully to queue {QueueName}", queueName);

                await sender.DisposeAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending message to Service Bus queue {QueueName}", queueName);
                throw;
            }
        }
    }
}

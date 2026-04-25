using RabbitMQ.Client;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace RabbitMQSecondProj.RabbitMq
{
    public class RabbitMqService : IRabbitMqService
    {
        public async Task SendMessageAsync(object obj)
        {
           var message = JsonSerializer.Serialize(obj);
           await SendMessageAsync(message);
        }

        public async Task SendMessageAsync(string message)
        {
            try
            {

                var url = Environment.GetEnvironmentVariable("CLOUDAMQP_URL") ?? "amqp://localhost";
                var factory = new ConnectionFactory() { Uri = new Uri(url) };
                await using var connection = await factory.CreateConnectionAsync();
                await using var channel = await connection.CreateChannelAsync();

                {
                    await channel.QueueDeclareAsync(queue: "MyQueue",
                    durable: false,
                    exclusive: false,
                    autoDelete: false,
                    arguments: null);

                    var body = Encoding.UTF8.GetBytes(message);

                    await channel.BasicPublishAsync(
                    exchange: string.Empty,
                    routingKey: "MyQueue",
                    body: body);
                }
            }
            catch (Exception ex)

            {
                Console.WriteLine($"!!! ОШИБКА ОТПРАВКИ: {ex.Message}");
                throw;

            }
        }

    }
}

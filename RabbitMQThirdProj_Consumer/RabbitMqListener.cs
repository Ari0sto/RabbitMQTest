using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace RabbitMQThirdProj_Consumer
{
    public class RabbitMqListener : BackgroundService
    {
        private readonly ILogger<RabbitMqListener> _logger;
        private IConnection? _connection;
        private IChannel? _channel;

        // logger
        public RabbitMqListener(ILogger<RabbitMqListener> logger)
        {
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            // 1)log
            _logger.LogInformation(">>> ПОПЫТКА СВЯЗИ С ОБЛАКОМ CLOUDAMQP...");

            try
            {
                var url = Environment.GetEnvironmentVariable("CLOUDAMQP_URL") ?? "amqp://localhost";
                var factory = new ConnectionFactory() { Uri = new Uri(url) };

                // Создаем соединение и канал
                _connection = await factory.CreateConnectionAsync(stoppingToken);
                _channel = await _connection.CreateChannelAsync(cancellationToken: stoppingToken);


                await _channel.QueueDeclareAsync(
                    queue: "MyQueue",
                    durable: false,
                    exclusive: false,
                    autoDelete: false,
                    arguments: null,
                    cancellationToken: stoppingToken);

                var consumer = new AsyncEventingBasicConsumer(_channel);

                consumer.ReceivedAsync += async (sender, ea) =>
                {
                    var body = ea.Body.ToArray();
                    var message = Encoding.UTF8.GetString(body);

                    // Вывод полученного сообщения в консоль
                    _logger.LogInformation($"[✓] Получено сообщение из RabbitMQ: {message}");



                    await Task.CompletedTask;
                };

                await _channel.BasicConsumeAsync(
                    queue: "MyQueue",
                    autoAck: true,
                    consumer: consumer,
                    cancellationToken: stoppingToken);

                _logger.LogInformation("Слушатель RabbitMQ запущен и ожидает сообщения...");

                await Task.Delay(Timeout.Infinite, stoppingToken);
            }


            catch (Exception ex)
            {
                _logger.LogError($"!!! ОШИБКА ПОДКЛЮЧЕНИЯ: {ex.Message}");
            }
        }

        // Этот метод сработает при выключении приложения для очистки ресурсов
        public override async Task StopAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Закрытие подключений RabbitMQ...");
            if (_channel != null) await _channel.CloseAsync(cancellationToken);
            if (_connection != null) await _connection.CloseAsync(cancellationToken);

            await base.StopAsync(cancellationToken);
        }
    }
}

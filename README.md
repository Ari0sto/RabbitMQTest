# RabbitMQ Microservices Demo

Этот проект демонстрирует базовую микросервисную архитектуру с использованием брокера сообщений **RabbitMQ** (через облако CloudAMQP) на базе ASP.NET Core 8.

Проект разделен на три независимые части

1. **`RabbitMQFirstProj` (Producer / Web API)**
   - Точка входа для пользователя (Swagger).
   - Принимает HTTP POST запросы с текстом сообщения.
   - Использует внедренный сервис для моментальной отправки сообщения в очередь и сразу возвращает пользователю ответ `200 OK`.

2. **`RabbitMQSecondProj` (Shared Library / Class Library)**
   - Общая библиотека, содержащая интерфейс `IRabbitMqService` и его реализацию `RabbitMqService`.
   - Инкапсулирует в себе всю логику подключения к облаку CloudAMQP и метод `BasicPublishAsync`.
   - Подключена как зависимость к Продюсеру.

3. **`RabbitMQThirdProj_Consumer` (Consumer / Background Worker)**
   - Независимое фоновое приложение.
   - Использует `BackgroundService` для постоянного прослушивания очереди `MyQueue`.
   - Как только сообщение попадает в облако, Консьюмер моментально перехватывает его (через `AsyncEventingBasicConsumer`), удаляет из очереди (`autoAck: true`) и выводит в консоль.

## Стек технологий
- C# / .NET 8
- ASP.NET Core Web API
- `RabbitMQ.Client` (версия 7.x - полностью асинхронный API)
- CloudAMQP (Облачный хостинг брокера)
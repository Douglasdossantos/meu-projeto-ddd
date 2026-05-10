using ComprasProgramadas.Application.Shared;
using Confluent.Kafka;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace ComprasProgramadas.Infrastructure.Messaging;

public sealed class KafkaEventPublisher : IEventPublisher, IDisposable
{
    private readonly IProducer<string, string> _producer;
    private readonly ILogger<KafkaEventPublisher> _logger;

    public KafkaEventPublisher(string bootstrapServers, ILogger<KafkaEventPublisher> logger)
    {
        _logger = logger;
        var config = new ProducerConfig
        {
            BootstrapServers = bootstrapServers,
            Acks = Acks.All,
            EnableIdempotence = true,
            MessageSendMaxRetries = 3,
            RetryBackoffMs = 1000
        };
        _producer = new ProducerBuilder<string, string>(config).Build();
    }

    public async Task PublicarAsync<T>(string topico, T mensagem, CancellationToken ct = default) where T : class
    {
        try
        {
            var payload = JsonSerializer.Serialize(mensagem, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                WriteIndented = false
            });

            var result = await _producer.ProduceAsync(topico,
                new Message<string, string>
                {
                    Key = Guid.NewGuid().ToString(),
                    Value = payload
                }, ct);

            _logger.LogInformation(
                "Evento publicado no tópico {Topico} - Partition: {Partition} Offset: {Offset}",
                topico, result.Partition.Value, result.Offset.Value);
        }
        catch (ProduceException<string, string> ex)
        {
            _logger.LogError(ex, "Erro ao publicar evento no Kafka - Tópico: {Topico}", topico);
            throw;
        }
    }

    public void Dispose() => _producer?.Dispose();
}

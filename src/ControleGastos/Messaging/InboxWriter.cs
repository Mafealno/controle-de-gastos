using System.Text.Json;
using ControleGastos.Data;
using Microsoft.EntityFrameworkCore;

namespace ControleGastos.Messaging;

/// <summary>Grava um lote na caixa de entrada e avança o checkpoint da fonte, tudo em um único SaveChanges (atômico).</summary>
public sealed class InboxWriter(GastosDbContext context, TimeProvider timeProvider)
{
    /// <returns>Quantidade de mensagens realmente inseridas (as já existentes são ignoradas).</returns>
    public async Task<int> WriteAsync(string sourceName, MessageBatch batch, CancellationToken cancellationToken)
    {
        var batchIds = batch.Messages.Select(message => message.WaMessageId).Distinct().ToList();
        var existingIds = (await context.InboundMessages
                .Where(message => batchIds.Contains(message.WaMessageId))
                .Select(message => message.WaMessageId)
                .ToListAsync(cancellationToken))
            .ToHashSet();

        var now = timeProvider.GetUtcNow().UtcDateTime;
        var newMessages = new List<InboundMessage>();
        foreach (var sourceMessage in batch.Messages)
        {
            // Add devolve false quando o id já existe no banco ou repetido no próprio lote.
            if (existingIds.Add(sourceMessage.WaMessageId))
            {
                newMessages.Add(ToInboundMessage(sourceMessage, now));
            }
        }
        context.InboundMessages.AddRange(newMessages);

        var checkpoint = await context.Checkpoints.FindAsync([sourceName], cancellationToken);
        if (checkpoint is null)
        {
            context.Checkpoints.Add(new Checkpoint { Source = sourceName, Position = batch.NextCheckpoint, UpdatedAt = now });
        }
        else
        {
            checkpoint.Position = batch.NextCheckpoint;
            checkpoint.UpdatedAt = now;
        }

        await context.SaveChangesAsync(cancellationToken);
        return newMessages.Count;
    }

    public static InboundMessage ToInboundMessage(SourceMessage sourceMessage, DateTime receivedAt) => new()
    {
        WaMessageId = sourceMessage.WaMessageId,
        From = sourceMessage.From,
        Type = sourceMessage.Type,
        WaTimestamp = sourceMessage.Timestamp,
        ReceivedAt = receivedAt,
        Text = sourceMessage.Text,
        MediaRef = sourceMessage.MediaRef,
        RawPayload = JsonSerializer.Serialize(sourceMessage),
        Status = MessageStatus.Received
    };
}

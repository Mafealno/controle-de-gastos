using ControleGastos.Data;

namespace ControleGastos.Messaging;

/// <summary>Mensagem como entregue pela fonte. <paramref name="Timestamp"/> é UTC.</summary>
public sealed record SourceMessage(
    string WaMessageId,
    string From,
    MessageType Type,
    DateTime Timestamp,
    string? Text = null,
    string? MediaRef = null);

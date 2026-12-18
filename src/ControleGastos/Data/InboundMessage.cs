namespace ControleGastos.Data;

/// <summary>Mensagem recebida do WhatsApp, gravada antes de qualquer processamento.</summary>
public sealed class InboundMessage
{
    public long Id { get; set; }
    public required string WaMessageId { get; set; }
    public required string From { get; set; }
    public MessageType Type { get; set; }
    public DateTime WaTimestamp { get; set; }
    public DateTime ReceivedAt { get; set; }
    public required string RawPayload { get; set; }
    /// <summary>Texto da mensagem, quando for de texto.</summary>
    public string? Text { get; set; }
    /// <summary>Referência opaca da mídia na fonte, usada em OpenMediaAsync.</summary>
    public string? MediaRef { get; set; }
    public string? MediaPath { get; set; }
    public string? Transcript { get; set; }
    public MessageStatus Status { get; set; } = MessageStatus.Received;
    public int Attempts { get; set; }
    public string? LastError { get; set; }
    public DateTime? ProcessedAt { get; set; }
}

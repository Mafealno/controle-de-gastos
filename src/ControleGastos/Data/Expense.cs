namespace ControleGastos.Data;

/// <summary>Gasto mínimo; os campos de negócio entram na T05.</summary>
public sealed class Expense
{
    public long Id { get; set; }
    public long SourceMessageId { get; set; }
    public InboundMessage? SourceMessage { get; set; }
    public decimal Amount { get; set; }
    public required string Description { get; set; }
}

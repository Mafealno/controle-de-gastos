namespace ControleGastos.Data;

/// <summary>Posição de leitura de uma fonte de mensagens. A posição é opaca.</summary>
public sealed class Checkpoint
{
    public required string Source { get; set; }
    public required string Position { get; set; }
    public DateTime UpdatedAt { get; set; }
}

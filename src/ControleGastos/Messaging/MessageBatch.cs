namespace ControleGastos.Messaging;

/// <summary>Resultado de uma busca: as mensagens e o checkpoint a gravar depois delas.</summary>
public sealed record MessageBatch(IReadOnlyList<SourceMessage> Messages, string NextCheckpoint);

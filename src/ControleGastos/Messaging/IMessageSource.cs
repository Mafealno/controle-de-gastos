namespace ControleGastos.Messaging;

/// <summary>Fonte de mensagens por pull. O chamador grava na caixa e só então avança o checkpoint.</summary>
public interface IMessageSource
{
    /// <summary>Nome estável da fonte; é a chave do checkpoint.</summary>
    string Name { get; }

    /// <summary>Busca até <paramref name="max"/> mensagens após o checkpoint (null na primeira busca).</summary>
    Task<MessageBatch> PullAsync(string? checkpoint, int max, CancellationToken cancellationToken);

    Task<Stream> OpenMediaAsync(string mediaRef, CancellationToken cancellationToken);
}

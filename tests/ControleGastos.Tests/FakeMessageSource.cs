using ControleGastos.Messaging;

namespace ControleGastos.Tests;

/// <summary>Fonte em memória: o checkpoint é o índice (como texto) da próxima mensagem.</summary>
public sealed class FakeMessageSource(IReadOnlyList<SourceMessage> messages) : IMessageSource
{
    public string Name => "fake";

    public Task<MessageBatch> PullAsync(string? checkpoint, int max, CancellationToken cancellationToken)
    {
        var start = checkpoint is null ? 0 : int.Parse(checkpoint);
        var page = messages.Skip(start).Take(max).ToList();
        return Task.FromResult(new MessageBatch(page, (start + page.Count).ToString()));
    }

    public Task<Stream> OpenMediaAsync(string mediaRef, CancellationToken cancellationToken) =>
        Task.FromResult<Stream>(new MemoryStream());
}

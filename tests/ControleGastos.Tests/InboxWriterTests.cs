using ControleGastos.Data;
using ControleGastos.Messaging;
using FluentAssertions;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace ControleGastos.Tests;

public sealed class InboxWriterTests : IDisposable
{
    private readonly string databasePath = Path.Combine(Path.GetTempPath(), $"gastos-inbox-{Guid.NewGuid():N}.db");

    public void Dispose()
    {
        SqliteConnection.ClearAllPools();
        foreach (var suffix in new[] { "", "-wal", "-shm" })
        {
            File.Delete(databasePath + suffix);
        }
    }

    private DatabaseOptions Options => new() { DatabasePath = databasePath };

    private static SourceMessage Message(string id, string? text = "gastei 10") =>
        new(id, "5511999999999", MessageType.Text, new DateTime(2026, 12, 18, 10, 0, 0, DateTimeKind.Utc), text);

    private async Task<int> WriteAsync(string sourceName, MessageBatch batch)
    {
        await DatabaseInitializer.InitializeAsync(Options);
        await using var context = DatabaseInitializer.CreateContext(Options);
        return await new InboxWriter(context, TimeProvider.System).WriteAsync(sourceName, batch, CancellationToken.None);
    }

    private async Task<(List<InboundMessage> Messages, Checkpoint? Checkpoint)> ReadStateAsync()
    {
        await using var context = DatabaseInitializer.CreateContext(Options);
        var messages = await context.InboundMessages.OrderBy(message => message.Id).ToListAsync();
        var checkpoint = await context.Checkpoints.SingleOrDefaultAsync();
        return (messages, checkpoint);
    }

    [Fact]
    public void ToInboundMessage_MapsAllFieldsAndStartsAsReceived()
    {
        var source = new SourceMessage("wamid.1", "5511", MessageType.Audio,
            new DateTime(2026, 12, 18, 9, 0, 0, DateTimeKind.Utc), null, "media-1");
        var receivedAt = new DateTime(2026, 12, 18, 9, 5, 0, DateTimeKind.Utc);

        var inbound = InboxWriter.ToInboundMessage(source, receivedAt);

        inbound.WaMessageId.Should().Be("wamid.1");
        inbound.From.Should().Be("5511");
        inbound.Type.Should().Be(MessageType.Audio);
        inbound.WaTimestamp.Should().Be(source.Timestamp);
        inbound.ReceivedAt.Should().Be(receivedAt);
        inbound.Text.Should().BeNull();
        inbound.MediaRef.Should().Be("media-1");
        inbound.Status.Should().Be(MessageStatus.Received);
        inbound.RawPayload.Should().Contain("wamid.1");
    }

    [Fact]
    public async Task Write_StoresAllMessagesAsReceivedAndSavesCheckpoint_WhenBatchIsNew()
    {
        var inserted = await WriteAsync("fake", new MessageBatch([Message("a"), Message("b")], "2"));

        var (messages, checkpoint) = await ReadStateAsync();
        inserted.Should().Be(2);
        messages.Select(message => message.WaMessageId).Should().Equal("a", "b");
        messages.Should().OnlyContain(message => message.Status == MessageStatus.Received);
        messages[0].Text.Should().Be("gastei 10");
        checkpoint!.Source.Should().Be("fake");
        checkpoint.Position.Should().Be("2");
    }

    [Fact]
    public async Task Write_ReadsDatesBackAsUtc()
    {
        await WriteAsync("fake", new MessageBatch([Message("a")], "1"));

        var (messages, checkpoint) = await ReadStateAsync();
        messages[0].WaTimestamp.Kind.Should().Be(DateTimeKind.Utc);
        messages[0].WaTimestamp.Should().Be(new DateTime(2026, 12, 18, 10, 0, 0, DateTimeKind.Utc));
        messages[0].ReceivedAt.Kind.Should().Be(DateTimeKind.Utc);
        checkpoint!.UpdatedAt.Kind.Should().Be(DateTimeKind.Utc);
    }

    [Fact]
    public async Task Write_DoesNotDuplicateNorFail_WhenSameBatchIsWrittenTwice()
    {
        var batch = new MessageBatch([Message("a"), Message("b")], "2");
        await WriteAsync("fake", batch);

        var secondInserted = await WriteAsync("fake", batch);

        var (messages, checkpoint) = await ReadStateAsync();
        secondInserted.Should().Be(0);
        messages.Should().HaveCount(2);
        checkpoint!.Position.Should().Be("2");
    }

    [Fact]
    public async Task Write_InsertsOnlyNewMessageAndAdvancesCheckpoint_WhenOneAlreadyExists()
    {
        await WriteAsync("fake", new MessageBatch([Message("a")], "1"));

        var inserted = await WriteAsync("fake", new MessageBatch([Message("a"), Message("b")], "2"));

        var (messages, checkpoint) = await ReadStateAsync();
        inserted.Should().Be(1);
        messages.Select(message => message.WaMessageId).Should().Equal("a", "b");
        checkpoint!.Position.Should().Be("2");
    }

    [Fact]
    public async Task Write_InsertsOnce_WhenBatchRepeatsSameMessageId()
    {
        var inserted = await WriteAsync("fake", new MessageBatch([Message("a"), Message("a")], "2"));

        var (messages, _) = await ReadStateAsync();
        inserted.Should().Be(1);
        messages.Should().ContainSingle();
    }

    [Fact]
    public async Task Write_StoresNothingAndKeepsCheckpoint_WhenFailureHappensMidWrite()
    {
        await WriteAsync("fake", new MessageBatch([Message("a")], "1"));
        // From nulo viola NOT NULL ao gravar a segunda mensagem do lote, depois da primeira já estar no contexto.
        var broken = Message("c") with { From = null! };

        var failing = () => WriteAsync("fake", new MessageBatch([Message("b"), broken], "3"));

        await failing.Should().ThrowAsync<DbUpdateException>();
        var (messages, checkpoint) = await ReadStateAsync();
        messages.Select(message => message.WaMessageId).Should().Equal("a");
        checkpoint!.Position.Should().Be("1");
    }

    [Fact]
    public async Task NextPull_StartsFromOldCheckpointWithoutLosingMessages_WhenProcessDiedBetweenPullAndWrite()
    {
        var source = new FakeMessageSource([Message("a"), Message("b"), Message("c")]);
        await WriteAsync(source.Name, await source.PullAsync(null, 2, CancellationToken.None));
        var (_, checkpointBeforeCrash) = await ReadStateAsync();

        // O processo morre aqui: a busca aconteceu, o writer nunca foi chamado.
        _ = await source.PullAsync(checkpointBeforeCrash!.Position, 2, CancellationToken.None);

        var (messagesAfterCrash, checkpointAfterCrash) = await ReadStateAsync();
        messagesAfterCrash.Should().HaveCount(2);
        checkpointAfterCrash!.Position.Should().Be("2");

        var retry = await source.PullAsync(checkpointAfterCrash.Position, 2, CancellationToken.None);
        await WriteAsync(source.Name, retry);

        var (finalMessages, finalCheckpoint) = await ReadStateAsync();
        finalMessages.Select(message => message.WaMessageId).Should().Equal("a", "b", "c");
        finalCheckpoint!.Position.Should().Be("3");
    }
}

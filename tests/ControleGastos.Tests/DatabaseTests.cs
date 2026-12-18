using ControleGastos.Data;
using FluentAssertions;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace ControleGastos.Tests;

public sealed class DatabaseTests : IDisposable
{
    private readonly string databasePath = Path.Combine(Path.GetTempPath(), $"gastos-test-{Guid.NewGuid():N}.db");

    public void Dispose()
    {
        SqliteConnection.ClearAllPools();
        foreach (var suffix in new[] { "", "-wal", "-shm" })
        {
            File.Delete(databasePath + suffix);
        }
    }

    private DatabaseOptions Options => new() { DatabasePath = databasePath };

    private static InboundMessage NewMessage(string waMessageId) => new()
    {
        WaMessageId = waMessageId,
        From = "5511999999999",
        Type = MessageType.Text,
        WaTimestamp = DateTime.UtcNow,
        ReceivedAt = DateTime.UtcNow,
        RawPayload = "{}"
    };

    private async Task<GastosDbContext> CreateInitializedContextAsync()
    {
        await DatabaseInitializer.InitializeAsync(Options);
        return DatabaseInitializer.CreateContext(Options);
    }

    private async Task<List<string>> QueryStringsAsync(string sql)
    {
        await using var connection = new SqliteConnection($"Data Source={databasePath}");
        await connection.OpenAsync();
        await using var command = connection.CreateCommand();
        command.CommandText = sql;
        await using var reader = await command.ExecuteReaderAsync();
        var values = new List<string>();
        while (await reader.ReadAsync())
        {
            values.Add(reader.GetString(0));
        }
        return values;
    }

    [Fact]
    public async Task Initialize_CreatesTablesAndUniqueIndex_WhenFileDoesNotExist()
    {
        File.Exists(databasePath).Should().BeFalse();

        await DatabaseInitializer.InitializeAsync(Options);

        var tables = await QueryStringsAsync("SELECT name FROM sqlite_master WHERE type = 'table'");
        tables.Should().Contain(["InboundMessages", "Expenses", "Checkpoints"]);
        var uniqueIndexes = await QueryStringsAsync(
            "SELECT name FROM sqlite_master WHERE type = 'index' AND tbl_name = 'InboundMessages' AND sql LIKE 'CREATE UNIQUE INDEX%' AND sql LIKE '%WaMessageId%'");
        uniqueIndexes.Should().ContainSingle();
    }

    [Fact]
    public async Task SaveChanges_Fails_WhenWaMessageIdIsDuplicated()
    {
        await using (var context = await CreateInitializedContextAsync())
        {
            context.InboundMessages.Add(NewMessage("wamid.X"));
            await context.SaveChangesAsync();
        }

        await using var secondContext = DatabaseInitializer.CreateContext(Options);
        secondContext.InboundMessages.Add(NewMessage("wamid.X"));
        var save = () => secondContext.SaveChangesAsync();

        await save.Should().ThrowAsync<DbUpdateException>();
        await using var verification = DatabaseInitializer.CreateContext(Options);
        (await verification.InboundMessages.CountAsync(message => message.WaMessageId == "wamid.X")).Should().Be(1);
    }

    [Fact]
    public async Task Initialize_SetsJournalModeToWal()
    {
        await DatabaseInitializer.InitializeAsync(Options);

        var journalMode = await QueryStringsAsync("PRAGMA journal_mode");
        journalMode.Should().ContainSingle().Which.Should().Be("wal");
    }

    [Fact]
    public async Task SaveChanges_Fails_WhenExpenseReusesSourceMessageId()
    {
        await using var context = await CreateInitializedContextAsync();
        var message = NewMessage("wamid.A");
        context.InboundMessages.Add(message);
        await context.SaveChangesAsync();
        context.Expenses.Add(new Expense { SourceMessageId = message.Id, Amount = 10.50m, Description = "lunch" });
        await context.SaveChangesAsync();

        context.Expenses.Add(new Expense { SourceMessageId = message.Id, Amount = 5m, Description = "coffee" });
        var save = () => context.SaveChangesAsync();

        await save.Should().ThrowAsync<DbUpdateException>();
    }

    [Fact]
    public async Task SaveChanges_Fails_WhenExpenseSourceMessageDoesNotExist()
    {
        await using var context = await CreateInitializedContextAsync();
        context.Expenses.Add(new Expense { SourceMessageId = 9999, Amount = 1m, Description = "orphan" });

        var save = () => context.SaveChangesAsync();

        await save.Should().ThrowAsync<DbUpdateException>();
    }

    [Fact]
    public async Task NewMessage_IsReadBackAsReceivedWithZeroAttempts()
    {
        await using (var context = await CreateInitializedContextAsync())
        {
            context.InboundMessages.Add(NewMessage("wamid.B"));
            await context.SaveChangesAsync();
        }

        await using var freshContext = DatabaseInitializer.CreateContext(Options);
        var stored = await freshContext.InboundMessages.SingleAsync();
        stored.Status.Should().Be(MessageStatus.Received);
        stored.Attempts.Should().Be(0);
        var rawStatus = await QueryStringsAsync("SELECT Status FROM InboundMessages");
        rawStatus.Should().ContainSingle().Which.Should().Be("Received");
    }

    [Fact]
    public void DefaultDatabasePath_IsUnderLocalAppData()
    {
        var expected = Path.Combine(
            Environment.GetEnvironmentVariable("LOCALAPPDATA")!, "ControleGastos", "gastos.db");

        DatabaseOptions.DefaultDatabasePath.Should().Be(expected);
    }
}

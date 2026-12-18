using Microsoft.EntityFrameworkCore;

namespace ControleGastos.Data;

/// <summary>Aplica as migrations no banco indicado pelas opções e liga o modo WAL.</summary>
public static class DatabaseInitializer
{
    public static GastosDbContext CreateContext(DatabaseOptions options)
    {
        var contextOptions = new DbContextOptionsBuilder<GastosDbContext>()
            .UseSqlite($"Data Source={options.DatabasePath}")
            .Options;
        return new GastosDbContext(contextOptions);
    }

    public static async Task InitializeAsync(DatabaseOptions options, CancellationToken cancellationToken = default)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(options.DatabasePath))!);

        await using var context = CreateContext(options);
        await context.Database.MigrateAsync(cancellationToken);
        // O modo WAL é persistente no arquivo; basta ligar uma vez.
        await context.Database.ExecuteSqlRawAsync("PRAGMA journal_mode=WAL;", cancellationToken);
    }
}

using ControleGastos.Data;
using FluentAssertions;
using Microsoft.Data.Sqlite;

namespace ControleGastos.Tests;

public sealed class DatabaseOptionsTests
{
    private readonly DatabaseOptionsValidator validator = new();

    [Fact]
    public void Validate_Succeeds_WhenNotConfigured()
    {
        var options = new DatabaseOptions();

        options.DatabasePath.Should().Be(DatabaseOptions.DefaultDatabasePath);
        validator.Validate(null, options).Succeeded.Should().BeTrue();
    }

    [Fact]
    public void Validate_Succeeds_WhenPathIsAFile()
    {
        var options = new DatabaseOptions { DatabasePath = Path.Combine(Path.GetTempPath(), "x", "gastos.db") };

        validator.Validate(null, options).Succeeded.Should().BeTrue();
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("a\0b.db")]
    public void Validate_Fails_WhenPathIsEmptyOrHasInvalidCharacters(string path)
    {
        var result = validator.Validate(null, new DatabaseOptions { DatabasePath = path });

        result.Failed.Should().BeTrue();
        result.FailureMessage.Should().Contain("Database:DatabasePath");
    }

    [Fact]
    public void Validate_Fails_WhenPathIsADirectory()
    {
        var path = Path.GetTempPath() + Path.DirectorySeparatorChar;

        var result = validator.Validate(null, new DatabaseOptions { DatabasePath = path });

        result.Failed.Should().BeTrue();
        result.FailureMessage.Should().Contain("arquivo");
    }

    [Fact]
    public async Task Initialize_CreatesDatabaseAtConfiguredPath()
    {
        var directory = Path.Combine(Path.GetTempPath(), $"gastos-options-{Guid.NewGuid():N}");
        var options = new DatabaseOptions { DatabasePath = Path.Combine(directory, "custom.db") };
        try
        {
            await DatabaseInitializer.InitializeAsync(options);

            File.Exists(options.DatabasePath).Should().BeTrue();
        }
        finally
        {
            SqliteConnection.ClearAllPools();
            Directory.Delete(directory, recursive: true);
        }
    }
}

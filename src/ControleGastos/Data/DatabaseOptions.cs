using Microsoft.Extensions.Options;

namespace ControleGastos.Data;

/// <summary>Configuração do banco. Em produção o caminho vem do volume do Docker (ADR-003); o padrão é só para desenvolvimento.</summary>
public sealed class DatabaseOptions
{
    public const string SectionName = "Database";

    public static string DefaultDatabasePath { get; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "ControleGastos",
        "gastos.db");

    /// <summary>Caminho do arquivo SQLite. Quando não configurado, vale o padrão em %LOCALAPPDATA%.</summary>
    public string DatabasePath { get; set; } = DefaultDatabasePath;
}

public sealed class DatabaseOptionsValidator : IValidateOptions<DatabaseOptions>
{
    public ValidateOptionsResult Validate(string? name, DatabaseOptions options)
    {
        var path = options.DatabasePath;
        if (string.IsNullOrWhiteSpace(path))
        {
            return ValidateOptionsResult.Fail("Database:DatabasePath não pode ser vazio. Informe o caminho do arquivo do banco ou remova a chave para usar o padrão.");
        }

        if (path.IndexOfAny(Path.GetInvalidPathChars()) >= 0)
        {
            return ValidateOptionsResult.Fail($"Database:DatabasePath contém caracteres inválidos: '{path}'.");
        }

        if (path.EndsWith(Path.DirectorySeparatorChar) || path.EndsWith(Path.AltDirectorySeparatorChar))
        {
            return ValidateOptionsResult.Fail($"Database:DatabasePath deve apontar para um arquivo, não para uma pasta: '{path}'.");
        }

        return ValidateOptionsResult.Success;
    }
}

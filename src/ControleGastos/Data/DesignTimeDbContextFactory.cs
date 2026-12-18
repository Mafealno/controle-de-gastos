using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace ControleGastos.Data;

/// <summary>Usada só pelas ferramentas do EF (dotnet ef); aponta para um arquivo temporário, nunca para o banco real.</summary>
public sealed class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<GastosDbContext>
{
    public GastosDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<GastosDbContext>()
            .UseSqlite($"Data Source={Path.Combine(Path.GetTempPath(), "controle-gastos-design-time.db")}")
            .Options;
        return new GastosDbContext(options);
    }
}

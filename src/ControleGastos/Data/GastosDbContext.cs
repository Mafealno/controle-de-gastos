using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace ControleGastos.Data;

public sealed class GastosDbContext(DbContextOptions<GastosDbContext> options) : DbContext(options)
{
    public DbSet<InboundMessage> InboundMessages => Set<InboundMessage>();
    public DbSet<Expense> Expenses => Set<Expense>();
    public DbSet<Checkpoint> Checkpoints => Set<Checkpoint>();

    // SQLite não guarda o Kind: grava em UTC e devolve com Kind=Utc.
    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Properties<DateTime>().HaveConversion<UtcDateTimeConverter>();
        configurationBuilder.Properties<DateTime?>().HaveConversion<NullableUtcDateTimeConverter>();
    }

    private sealed class UtcDateTimeConverter() : ValueConverter<DateTime, DateTime>(
        value => value.ToUniversalTime(), value => DateTime.SpecifyKind(value, DateTimeKind.Utc));

    private sealed class NullableUtcDateTimeConverter() : ValueConverter<DateTime?, DateTime?>(
        value => value.HasValue ? value.Value.ToUniversalTime() : value,
        value => value.HasValue ? DateTime.SpecifyKind(value.Value, DateTimeKind.Utc) : value);

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<InboundMessage>(entity =>
        {
            entity.HasIndex(message => message.WaMessageId).IsUnique();
            entity.Property(message => message.Type).HasConversion<string>().IsRequired();
            entity.Property(message => message.Status).HasConversion<string>().IsRequired()
                .HasDefaultValue(MessageStatus.Received);
        });

        modelBuilder.Entity<Expense>(entity =>
        {
            entity.Property(expense => expense.Amount).HasColumnType("decimal(18,2)");
            entity.HasIndex(expense => expense.SourceMessageId).IsUnique();
            entity.HasOne(expense => expense.SourceMessage)
                .WithMany()
                .HasForeignKey(expense => expense.SourceMessageId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Checkpoint>(entity => entity.HasKey(checkpoint => checkpoint.Source));
    }
}

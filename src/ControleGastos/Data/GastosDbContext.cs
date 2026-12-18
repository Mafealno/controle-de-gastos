using Microsoft.EntityFrameworkCore;

namespace ControleGastos.Data;

public sealed class GastosDbContext(DbContextOptions<GastosDbContext> options) : DbContext(options)
{
    public DbSet<InboundMessage> InboundMessages => Set<InboundMessage>();
    public DbSet<Expense> Expenses => Set<Expense>();
    public DbSet<Checkpoint> Checkpoints => Set<Checkpoint>();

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

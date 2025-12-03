using FluxoCaixa.OCDS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FluxoCaixa.OCDS.Application.Data.Configurations;

public class TransactionLogConfiguration : IEntityTypeConfiguration<TransactionLog>
{
    public void Configure(EntityTypeBuilder<TransactionLog> builder)
    {
        builder.ToTable("TransactionLogs");

        builder.HasKey(log => log.Id);

        builder.Property(log => log.Id)
            .ValueGeneratedOnAdd();

        builder.HasOne(log => log.Transaction)
            .WithMany(t => t.Logs)
            .HasForeignKey(log => log.TransactionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Property(log => log.Action)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(log => log.ChangedBy)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(log => log.ChangedAt)
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.Property(log => log.OldValue)
            .HasColumnType("jsonb")
            .IsRequired(false);

        builder.Property(log => log.NewValue)
            .HasColumnType("jsonb")
            .IsRequired(false);

        builder.HasIndex(log => log.TransactionId);
        builder.HasIndex(log => log.Action);
        builder.HasIndex(log => log.ChangedAt);
    }
}

using FluxoCaixa.OCDS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FluxoCaixa.OCDS.Infrastructure.Configuration;

public class TransactionConfiguration : IEntityTypeConfiguration<Transaction>
{
    public void Configure(EntityTypeBuilder<Transaction> builder)
    {
        // Nome da tabela
        builder.ToTable("Transactions");

        // Chave primária
        builder.HasKey(t => t.Id);

        // ID gerado automaticamente
        builder.Property(t => t.Id)
            .ValueGeneratedOnAdd();

        // Data da transação
        builder.Property(t => t.TransactionDate)
            .IsRequired();

        // Descrição
        builder.Property(t => t.Description)
            .IsRequired()
            .HasMaxLength(255);

        // Valor
        builder.Property(t => t.Amount)
            .IsRequired()
            .HasColumnType("decimal(18,2)");

        // Se é receita ou despesa
        builder.Property(t => t.IsIncome)
            .IsRequired();

        // Soft delete
        builder.Property(t => t.IsDeleted)
            .HasDefaultValue(false);

        // Auditoria
        builder.Property(t => t.CreatedAt)
            .IsRequired()
            .HasDefaultValueSql("CURRENT_TIMESTAMP");

        builder.Property(t => t.CreatedBy)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(t => t.UpdatedAt)
            .IsRequired(false);

        builder.Property(t => t.UpdatedBy)
            .HasMaxLength(100)
            .IsRequired(false);

        // Uploads (opcionais)
        builder.Property(t => t.ReceiptUrl)
            .HasMaxLength(500);

        builder.Property(t => t.ReceiptFileName)
            .HasMaxLength(255);

        builder.Property(t => t.ReceiptContentType)
            .HasMaxLength(100);

        // 🔗 Relacionamento com Category
        builder.HasOne(t => t.Category)
            .WithMany() // supondo que Category não tenha ICollection<Transaction>
            .HasForeignKey(t => t.CategoryId)
            .OnDelete(DeleteBehavior.SetNull);

        // 🔗 Relacionamento com Member
        builder.HasOne(t => t.Member)
            .WithMany() // se depois você quiser: .WithMany(m => m.Transactions)
            .HasForeignKey(t => t.MemberId)
            .OnDelete(DeleteBehavior.SetNull); // não apaga as transações se o membro for removido

        // 🔗 Relacionamento com Logs
        builder.HasMany(t => t.Logs)
            .WithOne(l => l.Transaction)
            .HasForeignKey(l => l.TransactionId)
            .OnDelete(DeleteBehavior.Cascade);

        // Índices para performance
        builder.HasIndex(t => t.TransactionDate);
        builder.HasIndex(t => t.IsIncome);
        builder.HasIndex(t => t.MemberId);
        builder.HasIndex(t => t.CategoryId);
    }
}


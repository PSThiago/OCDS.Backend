using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using FluxoCaixa.OCDS.Domain.Entities;

public class MemberConfiguration : IEntityTypeConfiguration<Member>
{
    public void Configure(EntityTypeBuilder<Member> builder)
    {
        // 🧱 Nome da tabela
        builder.ToTable("Members");

        // 🔑 Chave primária
        builder.HasKey(t => t.Id);

        builder.Property(t => t.Id)
            .ValueGeneratedOnAdd();

        // 📛 Nome completo
        builder.Property(t => t.FullName)
            .IsRequired()
            .HasMaxLength(150);

        // 📧 E-mail
        builder.Property(t => t.Email)
            .IsRequired()
            .HasMaxLength(150);

        // Opcional: índice único no e-mail (caso queira evitar duplicidade de membros)
        builder.HasIndex(t => t.Email)
            .IsUnique();

        // ☎️ Telefone
        builder.Property(t => t.PhoneNumber)
            .HasMaxLength(20);

        // 🎂 Data de nascimento
        builder.Property(t => t.BirthDate)
            .HasColumnType("date");

        // 🕓 Data de criação
        builder.Property(t => t.CreatedAt)
            .IsRequired();

        // ✅ Status ativo
        builder.Property(t => t.IsActive)
            .IsRequired();

        // 🔐 Relação opcional com IdentityUser
        builder
            .HasOne(t => t.IdentityUser)
            .WithOne() // sem navegação reversa
            .HasForeignKey<Member>(t => t.IdentityUserId)
            .OnDelete(DeleteBehavior.SetNull); // se o IdentityUser for apagado, mantém o membro

        // Opcional: coluna de chave estrangeira com tamanho compatível com o IdentityUser.Id
        builder.Property(t => t.IdentityUserId)
            .HasMaxLength(450); // tamanho padrão do Identity (nvarchar(450))
    }
}

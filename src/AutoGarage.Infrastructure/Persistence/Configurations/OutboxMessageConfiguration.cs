using AutoGarage.Application.Outbox.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AutoGarage.Infrastructure.Persistence.Configurations;

// Mapeia o registro da Application para a tabela criada pela migration V000010 (repositório de banco).
// As colunas Sent, SentAt, Attempts, NextAttemptAt e LastError não estão aqui de propósito:
// a API nunca as lê nem as grava, e o banco preenche os padrões delas.
public class OutboxMessageConfiguration : IEntityTypeConfiguration<OutboxMessage>
{
    public void Configure(EntityTypeBuilder<OutboxMessage> builder)
    {
        builder.ToTable("outbox");

        builder.HasKey(m => m.Id);

        builder.Property(m => m.Channel)
            .IsRequired()
            .HasConversion<int>();

        builder.Property(m => m.Recipient)
            .IsRequired()
            .HasMaxLength(254);

        builder.Property(m => m.Subject)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(m => m.Body)
            .IsRequired()
            .HasColumnType("text");

        builder.Property(m => m.CreatedAtUtc)
            .HasColumnName("CreatedAt")
            .IsRequired();
    }
}

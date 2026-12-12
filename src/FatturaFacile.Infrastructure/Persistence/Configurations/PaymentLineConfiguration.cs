// <copyright file="PaymentLineConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Treasury;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="PaymentLine"/> to the Laravel table "payment_lines".
/// </summary>
public sealed class PaymentLineConfiguration : IEntityTypeConfiguration<PaymentLine>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PaymentLine> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("payment_lines");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.PaymentBatchId).IsRequired();
        _ = builder.Property(e => e.LineNumber);
        _ = builder.Property(e => e.RecipientType).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.RecipientId);
        _ = builder.Property(e => e.RecipientName).HasMaxLength(PaymentLine.RecipientNameMaxLength).IsRequired();
        _ = builder.Property(e => e.RecipientIban).HasMaxLength(PaymentLine.IbanMaxLength).IsRequired();
        _ = builder.Property(e => e.RecipientBic).HasMaxLength(11);
        _ = builder.Property(e => e.Amount).HasPrecision(15, 2);
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.InstructionId).HasMaxLength(50).IsRequired();
        _ = builder.Property(e => e.EndToEndId).HasMaxLength(50).IsRequired();
        _ = builder.Property(e => e.RemittanceReference).HasMaxLength(PaymentLine.RemittanceMaxLength);
        _ = builder.Property(e => e.StructuredCreditorRef).HasMaxLength(50);
        _ = builder.Property(e => e.InvoiceId);
        _ = builder.Property(e => e.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.ExecutionDate).IsRequired();
        _ = builder.Property(e => e.ErrorCode).HasMaxLength(30);
        _ = builder.Property(e => e.ErrorMessage);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<PaymentBatch>().WithMany().HasForeignKey(e => e.PaymentBatchId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.PaymentBatchId, e.LineNumber });
        _ = builder.HasIndex(e => e.InvoiceId);
        _ = builder.HasIndex(e => e.EndToEndId);
        _ = builder.HasIndex(e => new { e.TenantId, e.Status, e.ExecutionDate });
    }
}

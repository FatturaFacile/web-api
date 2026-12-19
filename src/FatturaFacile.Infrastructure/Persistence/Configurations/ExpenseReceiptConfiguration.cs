// <copyright file="ExpenseReceiptConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ExpenseManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ExpenseReceipt"/> to the exm_receipts table.</summary>
public sealed class ExpenseReceiptConfiguration : IEntityTypeConfiguration<ExpenseReceipt>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ExpenseReceipt> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("exm_receipts");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.DocumentId);
        _ = builder.Property(e => e.Sha256).HasMaxLength(64);
        _ = builder.Property(e => e.Disk).HasMaxLength(30);
        _ = builder.Property(e => e.Path).HasMaxLength(500);
        _ = builder.Property(e => e.OriginalName).HasMaxLength(255);
        _ = builder.Property(e => e.MimeType).HasMaxLength(100);
        _ = builder.Property(e => e.SizeBytes);
        _ = builder.Property(e => e.OcrProvider).HasMaxLength(60);
        _ = builder.Property(e => e.OcrConfidence).HasPrecision(5, 4);
        _ = builder.Property(e => e.OcrPayloadJson);
        _ = builder.HasIndex(e => new { e.TenantId, e.Sha256 });
    }
}

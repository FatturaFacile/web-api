// <copyright file="RetailReturnConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.FiscalRetail;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>The mapping of <see cref="RetailReturn"/>.</summary>
public sealed class RetailReturnConfiguration : IEntityTypeConfiguration<RetailReturn>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<RetailReturn> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("retail_returns");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.PosSaleId);
        _ = builder.Property(e => e.PosSessionId);
        _ = builder.Property(e => e.CommercialDocumentId);
        _ = builder.Property(e => e.Number).HasMaxLength(50).IsRequired();
        _ = builder.Property(e => e.Reason).HasMaxLength(190);
        _ = builder.Property(e => e.RefundMethod).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.TotalNet).HasPrecision(15, 2);
        _ = builder.Property(e => e.TotalTax).HasPrecision(15, 2);
        _ = builder.Property(e => e.TotalGross).HasPrecision(15, 2);
        _ = builder.Property(e => e.CashRefunded).HasPrecision(15, 2);
        _ = builder.Property(e => e.OtherRefunded).HasPrecision(15, 2);
        _ = builder.Property(e => e.GiftCardRefunded).HasPrecision(15, 2);
        _ = builder.Property(e => e.StoreCreditCode).HasMaxLength(40);
        _ = builder.Property(e => e.UserId);
        _ = builder.HasIndex(e => new { e.TenantId, e.Number }).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.PosSaleId });
        _ = builder.HasIndex(e => new { e.TenantId, e.PosSessionId });
    }
}

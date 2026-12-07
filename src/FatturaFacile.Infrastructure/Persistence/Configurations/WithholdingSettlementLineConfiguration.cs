// <copyright file="WithholdingSettlementLineConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="WithholdingSettlementLine"/> to the Laravel table "withholding_settlement_lines": the lines go with their
/// settlement (cascade).
/// </summary>
public sealed class WithholdingSettlementLineConfiguration : IEntityTypeConfiguration<WithholdingSettlementLine>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<WithholdingSettlementLine> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("withholding_settlement_lines");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(l => l.TenantId);
        _ = builder.Property(l => l.WithholdingSettlementId).IsRequired();
        _ = builder.Property(l => l.PassiveInvoiceId).IsRequired();
        _ = builder.Property(l => l.SupplierPaymentId).IsRequired();
        _ = builder.Property(l => l.SupplierId).IsRequired();
        _ = builder.Property(l => l.InvoiceNumber).HasMaxLength(WithholdingSettlementLine.InvoiceNumberMaxLength).IsRequired();
        _ = builder.Property(l => l.PaidAt);
        _ = builder.Property(l => l.WithholdingType).HasMaxLength(WithholdingSettlementLine.CodeMaxLength).IsRequired();
        _ = builder.Property(l => l.Reason).HasMaxLength(WithholdingSettlementLine.CodeMaxLength);
        _ = builder.Property(l => l.F24Code).HasMaxLength(WithholdingSettlementLine.CodeMaxLength);
        _ = builder.Property(l => l.GrossPaid).HasPrecision(18, 2);
        _ = builder.Property(l => l.TaxableAmount).HasPrecision(18, 2);
        _ = builder.Property(l => l.RatePercent).HasPrecision(7, 2);
        _ = builder.Property(l => l.WithheldAmount).HasPrecision(18, 2);
        _ = builder.Property(l => l.DetailAssumed);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(l => l.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<WithholdingSettlement>().WithMany().HasForeignKey(l => l.WithholdingSettlementId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(l => l.WithholdingSettlementId);
    }
}

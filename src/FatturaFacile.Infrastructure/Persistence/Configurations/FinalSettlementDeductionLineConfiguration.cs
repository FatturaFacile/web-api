// <copyright file="FinalSettlementDeductionLineConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DownPayments;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="FinalSettlementDeductionLine"/> to the Laravel table "final_settlement_deduction_lines".
/// </summary>
public sealed class FinalSettlementDeductionLineConfiguration : IEntityTypeConfiguration<FinalSettlementDeductionLine>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<FinalSettlementDeductionLine> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("final_settlement_deduction_lines");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.ChainId).IsRequired();
        _ = builder.Property(e => e.FinalInvoiceId).IsRequired();
        _ = builder.Property(e => e.FinalInvoiceItemId);
        _ = builder.Property(e => e.ReferencedLinkId);
        _ = builder.Property(e => e.ReferencedInvoiceNumber).HasMaxLength(60);
        _ = builder.Property(e => e.ReferencedInvoiceDate);
        _ = builder.Property(e => e.VatPercentage).HasPrecision(7, 3);
        _ = builder.Property(e => e.DeductedNet).HasPrecision(18, 2);
        _ = builder.Property(e => e.DeductedVat).HasPrecision(18, 2);
        _ = builder.Property(e => e.DeductedGross).HasPrecision(18, 2);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<DownPaymentChain>().WithMany().HasForeignKey(e => e.ChainId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => e.ChainId);
        _ = builder.HasIndex(e => e.FinalInvoiceId);
        _ = builder.HasIndex(e => e.ReferencedLinkId);
    }
}

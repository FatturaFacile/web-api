// <copyright file="TaxVstRefundClaimConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.TaxPayments;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="TaxVstRefundClaim"/> to the tpc_vst_refund_claims table.</summary>
public sealed class TaxVstRefundClaimConfiguration : IEntityTypeConfiguration<TaxVstRefundClaim>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<TaxVstRefundClaim> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("tpc_vst_refund_claims");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.DeclarationId);
        _ = builder.Property(e => e.ClaimYear);
        _ = builder.Property(e => e.DueDate);
        _ = builder.Property(e => e.ClaimDeadline);
        _ = builder.Property(e => e.FiledAt);
        _ = builder.Property(e => e.RefundedOn);
        _ = builder.Property(e => e.FormData);
        _ = builder.Property(e => e.ClaimantName).HasMaxLength(190);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Notes).HasMaxLength(255);
        _ = builder.Property(e => e.GrossIncome).HasPrecision(15, 2);
        _ = builder.Property(e => e.WithheldAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.RefundAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.RefundedAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.RatePercent).HasPrecision(6, 2);
        _ = builder.HasIndex(e => new { e.TenantId, e.Status, e.ClaimDeadline });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}

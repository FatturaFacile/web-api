// <copyright file="ThreeWayMatchLogConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps the three-way match logs to "three_way_match_logs".
/// </summary>
public sealed class ThreeWayMatchLogConfiguration : IEntityTypeConfiguration<ThreeWayMatchLog>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ThreeWayMatchLog> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("three_way_match_logs");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(l => l.TenantId);
        _ = builder.Property(l => l.CompanyId);
        _ = builder.Property(l => l.PurchaseOrderId).IsRequired();
        _ = builder.Property(l => l.PurchaseReceiptId).IsRequired();
        _ = builder.Property(l => l.PassiveInvoiceId).IsRequired();
        _ = builder.Property(l => l.MatchStatus).HasMaxLength(50).IsRequired();
        _ = builder.Property(l => l.PoTotalAmount).HasPrecision(18, 2);
        _ = builder.Property(l => l.GrnTotalAmount).HasPrecision(18, 2);
        _ = builder.Property(l => l.InvoiceTotalAmount).HasPrecision(18, 2);
        _ = builder.Property(l => l.VarianceAmount).HasPrecision(18, 2);
        _ = builder.Property(l => l.VariancePercentage).HasPrecision(8, 2);
        _ = builder.Property(l => l.DiscrepancyDetails).IsRequired();
        _ = builder.Property(l => l.EvaluatedAt);
        _ = builder.Property(l => l.ApprovedBy);
        _ = builder.Property(l => l.TolerancePercent).HasPrecision(8, 2);
        _ = builder.Property(l => l.ToleranceAmount).HasPrecision(18, 2);
        _ = builder.Property(l => l.OverrideAt);
        _ = builder.Property(l => l.OverrideReason);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(l => l.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Company>().WithMany().HasForeignKey(l => l.CompanyId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasOne<PurchaseOrder>().WithMany().HasForeignKey(l => l.PurchaseOrderId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasOne<PurchaseReceipt>().WithMany().HasForeignKey(l => l.PurchaseReceiptId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasIndex(l => l.PassiveInvoiceId);
        _ = builder.HasIndex(l => l.MatchStatus);
        _ = builder.HasIndex(l => new { l.TenantId, l.MatchStatus, l.EvaluatedAt });
    }
}

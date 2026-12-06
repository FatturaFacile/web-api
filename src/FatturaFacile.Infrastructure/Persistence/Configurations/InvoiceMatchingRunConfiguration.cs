// <copyright file="InvoiceMatchingRunConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Procurement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps the evaluations of the invoice matching to "invoice_matching_runs".
/// </summary>
public sealed class InvoiceMatchingRunConfiguration : IEntityTypeConfiguration<InvoiceMatchingRun>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<InvoiceMatchingRun> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("invoice_matching_runs");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(r => r.TenantId);
        _ = builder.Property(r => r.CompanyId);
        _ = builder.Property(r => r.PassiveInvoiceId).IsRequired();
        _ = builder.Property(r => r.PurchaseOrderId);
        _ = builder.Property(r => r.SupplierId);
        _ = builder.Property(r => r.MatchType).HasMaxLength(10).IsRequired();
        _ = builder.Property(r => r.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(r => r.Trigger).HasMaxLength(20).IsRequired();
        _ = builder.Property(r => r.ReferenceSource).HasMaxLength(20).IsRequired();
        _ = builder.Property(r => r.ReferenceValue).HasMaxLength(InvoiceMatchingRun.ShortTextMaxLength);
        _ = builder.Property(r => r.Currency).HasMaxLength(10);
        _ = builder.Property(r => r.OrderedTotal).HasPrecision(18, 2);
        _ = builder.Property(r => r.ReceivedTotal).HasPrecision(18, 2);
        _ = builder.Property(r => r.InvoicedTotal).HasPrecision(18, 2);
        _ = builder.Property(r => r.VarianceAmount).HasPrecision(18, 2);
        _ = builder.Property(r => r.VariancePercent).HasPrecision(8, 2);
        _ = builder.Property(r => r.GrIrAmount).HasPrecision(18, 2);
        _ = builder.Property(r => r.PriceVarianceAmount).HasPrecision(18, 2);
        _ = builder.Property(r => r.LineCount);
        _ = builder.Property(r => r.DiscrepancyCount);
        _ = builder.Property(r => r.IsCurrent);
        _ = builder.Property(r => r.Reasons);
        _ = builder.Property(r => r.ToleranceSnapshot);
        _ = builder.Property(r => r.EvaluatedAt);
        _ = builder.Property(r => r.EvaluatedBy);
        _ = builder.Property(r => r.BlockedAt);
        _ = builder.Property(r => r.ReleasedAt);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(r => r.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Company>().WithMany().HasForeignKey(r => r.CompanyId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(r => r.PassiveInvoiceId);
        _ = builder.HasIndex(r => r.PurchaseOrderId);
        _ = builder.HasIndex(r => r.Status);
        _ = builder.HasIndex(r => new { r.TenantId, r.Status, r.EvaluatedAt });
        _ = builder.HasIndex(r => new { r.PassiveInvoiceId, r.IsCurrent });
    }
}

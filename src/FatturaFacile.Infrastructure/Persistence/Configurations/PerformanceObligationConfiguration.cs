// <copyright file="PerformanceObligationConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.SubscriptionBilling;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="PerformanceObligation"/> to the Laravel table "sub_performance_obligations".
/// </summary>
public sealed class PerformanceObligationConfiguration : IEntityTypeConfiguration<PerformanceObligation>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PerformanceObligation> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sub_performance_obligations");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.RevenueContractId).IsRequired();
        _ = builder.Property(e => e.PobCode).HasMaxLength(60).IsRequired();
        _ = builder.Property(e => e.Description).HasMaxLength(PerformanceObligation.DescriptionMaxLength).IsRequired();
        _ = builder.Property(e => e.StandaloneSellingPrice).HasPrecision(18, 2);
        _ = builder.Property(e => e.AllocatedTransactionPrice).HasPrecision(18, 2);
        _ = builder.Property(e => e.RecognitionMethod).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.StartDate);
        _ = builder.Property(e => e.EndDate);
        _ = builder.Property(e => e.RecognizedRevenueToDate).HasPrecision(18, 2);
        _ = builder.Property(e => e.DeferredRevenueBalance).HasPrecision(18, 2);
        _ = builder.Property(e => e.GlRevenueAccountId);
        _ = builder.Property(e => e.GlDeferredAccountId);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.InvoiceScheduleId);
        _ = builder.Property(e => e.SourceDocumentType).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.SourceDocumentId);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<RevenueContract>().WithMany().HasForeignKey(e => e.RevenueContractId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => e.RevenueContractId);
        _ = builder.HasIndex(e => e.SourceDocumentId);
    }
}

// <copyright file="RevenueRecognitionEntryConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.SubscriptionBilling;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="RevenueRecognitionEntry"/> to the Laravel table "sub_revenue_recognition_entries".
/// </summary>
public sealed class RevenueRecognitionEntryConfiguration : IEntityTypeConfiguration<RevenueRecognitionEntry>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<RevenueRecognitionEntry> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sub_revenue_recognition_entries");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.PerformanceObligationId).IsRequired();
        _ = builder.Property(e => e.RecognitionDate);
        _ = builder.Property(e => e.Amount).HasPrecision(18, 2);
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.GlJournalEntryId);
        _ = builder.Property(e => e.AuditHash).HasMaxLength(64).IsRequired();
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<PerformanceObligation>().WithMany().HasForeignKey(e => e.PerformanceObligationId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => e.PerformanceObligationId);
    }
}

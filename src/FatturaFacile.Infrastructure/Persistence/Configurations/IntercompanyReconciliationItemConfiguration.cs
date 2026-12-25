// <copyright file="IntercompanyReconciliationItemConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Intercompany;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="IntercompanyReconciliationItem"/>.
/// </summary>
public sealed class IntercompanyReconciliationItemConfiguration : IEntityTypeConfiguration<IntercompanyReconciliationItem>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<IntercompanyReconciliationItem> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.ToTable("ic_reconciliation_items");
        _ = builder.Property(e => e.ADocumentNumber).HasMaxLength(255);
        _ = builder.Property(e => e.BDocumentNumber).HasMaxLength(255);
        _ = builder.Property(e => e.ACurrency).HasMaxLength(3);
        _ = builder.Property(e => e.BCurrency).HasMaxLength(3);
        _ = builder.Property(e => e.AAmount).HasPrecision(20, 4);
        _ = builder.Property(e => e.ATax).HasPrecision(20, 4);
        _ = builder.Property(e => e.BAmount).HasPrecision(20, 4);
        _ = builder.Property(e => e.BTax).HasPrecision(20, 4);
        _ = builder.Property(e => e.Difference).HasPrecision(20, 4);
        _ = builder.Property(e => e.DifferenceGroupCurrency).HasPrecision(20, 4);
        _ = builder.Property(e => e.AdjustmentAmount).HasPrecision(20, 4);
        _ = builder.Property(e => e.Status).HasMaxLength(20);
        _ = builder.Property(e => e.AnomalyType).HasMaxLength(30);
        _ = builder.Property(e => e.AnomalyReason).HasMaxLength(60);
        _ = builder.Property(e => e.MatchKind).HasMaxLength(20);
        _ = builder.Property(e => e.ResolutionReason).HasMaxLength(500);
        _ = builder.HasIndex(e => e.BatchId);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}

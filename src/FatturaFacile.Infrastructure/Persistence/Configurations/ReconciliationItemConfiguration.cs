// <copyright file="ReconciliationItemConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="ReconciliationItem"/> to the Laravel table "reconciliation_items".
/// </summary>
public sealed class ReconciliationItemConfiguration : IEntityTypeConfiguration<ReconciliationItem>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ReconciliationItem> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("reconciliation_items");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(i => i.TenantId);
        _ = builder.Property(i => i.ReconciliationRunId).IsRequired();
        _ = builder.Property(i => i.ItemReference).HasMaxLength(ReconciliationItem.ReferenceMaxLength).IsRequired();
        _ = builder.Property(i => i.ItemAmount).HasPrecision(18, ReconciliationRun.AmountDecimals);
        _ = builder.Property(i => i.VarianceAmount).HasPrecision(18, ReconciliationRun.AmountDecimals);
        _ = builder.Property(i => i.IsMatched);
        _ = builder.Property(i => i.MatchType).HasMaxLength(ReconciliationTypes.MaxLength).IsRequired();

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(i => i.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<ReconciliationRun>().WithMany().HasForeignKey(i => i.ReconciliationRunId).OnDelete(DeleteBehavior.Cascade);
    }
}

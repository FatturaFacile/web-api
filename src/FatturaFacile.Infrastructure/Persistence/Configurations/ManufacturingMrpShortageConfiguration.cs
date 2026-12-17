// <copyright file="ManufacturingMrpShortageConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Manufacturing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ManufacturingMrpShortage"/>.</summary>
public sealed class ManufacturingMrpShortageConfiguration : IEntityTypeConfiguration<ManufacturingMrpShortage>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ManufacturingMrpShortage> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("mfg_mrp_shortages");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.MrpRunId);
        _ = builder.Property(e => e.ItemId).HasColumnName("mfg_item_id");
        _ = builder.Property(e => e.RequiredDate);
        _ = builder.Property(e => e.GrossRequirement).HasPrecision(15, 4);
        _ = builder.Property(e => e.AvailableInventory).HasPrecision(15, 4);
        _ = builder.Property(e => e.ScheduledReceipts).HasPrecision(15, 4);
        _ = builder.Property(e => e.SafetyStock).HasPrecision(15, 4);
        _ = builder.Property(e => e.NetShortage).HasPrecision(15, 4);
        _ = builder.Property(e => e.RecommendedAction).HasMaxLength(50).IsRequired();
        _ = builder.HasIndex(e => new { e.TenantId, e.MrpRunId });
    }
}

// <copyright file="ManufacturingMrpRunConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Manufacturing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ManufacturingMrpRun"/>.</summary>
public sealed class ManufacturingMrpRunConfiguration : IEntityTypeConfiguration<ManufacturingMrpRun>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ManufacturingMrpRun> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("mfg_mrp_runs");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.RunNumber).HasMaxLength(50).IsRequired();
        _ = builder.Property(e => e.RunType).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.HorizonStartDate);
        _ = builder.Property(e => e.HorizonEndDate);
        _ = builder.Property(e => e.TotalItemsProcessed);
        _ = builder.Property(e => e.TotalPlannedOrders);
        _ = builder.Property(e => e.TotalShortages);
        _ = builder.Property(e => e.ExecutedBy);
        _ = builder.Property(e => e.ExecutedAt);
        _ = builder.HasIndex(e => new { e.TenantId, e.RunNumber }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}

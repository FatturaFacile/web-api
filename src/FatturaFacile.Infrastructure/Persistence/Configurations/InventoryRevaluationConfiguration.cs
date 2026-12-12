// <copyright file="InventoryRevaluationConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="InventoryRevaluation"/> to "inventory_revaluations".
/// </summary>
public sealed class InventoryRevaluationConfiguration : IEntityTypeConfiguration<InventoryRevaluation>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<InventoryRevaluation> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("inventory_revaluations");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.SourceType).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.SourceId).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.PostingDate);
        _ = builder.Property(e => e.TotalInventoryDelta).HasPrecision(18, 2);
        _ = builder.Property(e => e.TotalCogsDelta).HasPrecision(18, 2);
        _ = builder.Property(e => e.TotalVarianceDelta).HasPrecision(18, 2);
        _ = builder.Property(e => e.JournalEntryId);
        _ = builder.Property(e => e.ReversalOfId);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.SourceType, e.SourceId });
        _ = builder.HasIndex(e => e.CompanyId);
    }
}

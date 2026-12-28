// <copyright file="GroupPerimeterConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.GroupConsolidation;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="GroupPerimeter"/> to "cons_perimeters".</summary>
public sealed class GroupPerimeterConfiguration : IEntityTypeConfiguration<GroupPerimeter>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<GroupPerimeter> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("cons_perimeters");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Code).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.Name).HasMaxLength(160).IsRequired();
        _ = builder.Property(e => e.HoldingTenantId);
        _ = builder.Property(e => e.PresentationCurrency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.AccountingStandard).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.FiscalYear);
        _ = builder.Property(e => e.PeriodStart);
        _ = builder.Property(e => e.PeriodEnd);
        _ = builder.Property(e => e.Status).HasMaxLength(12).IsRequired();
        _ = builder.Property(e => e.FxTolerance).HasPrecision(18, 4);
        _ = builder.Property(e => e.InTransitTolerance).HasPrecision(18, 4);
        _ = builder.Property(e => e.ExecutedAt);
        _ = builder.Property(e => e.FinalizedAt);
        _ = builder.HasIndex(e => new { e.TenantId, e.Code }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}

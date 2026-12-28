// <copyright file="OwnershipNodeConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.GroupConsolidation;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="OwnershipNode"/> to "cons_ownership_nodes".</summary>
public sealed class OwnershipNodeConfiguration : IEntityTypeConfiguration<OwnershipNode>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<OwnershipNode> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("cons_ownership_nodes");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.PerimeterId);
        _ = builder.Property(e => e.ParentNodeId);
        _ = builder.Property(e => e.Code).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.Name).HasMaxLength(160).IsRequired();
        _ = builder.Property(e => e.CompanyTenantId);
        _ = builder.Property(e => e.Country).HasMaxLength(2).IsRequired();
        _ = builder.Property(e => e.FunctionalCurrency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.DirectOwnershipPct).HasPrecision(7, 4);
        _ = builder.Property(e => e.ConsolidationMethod).HasMaxLength(16).IsRequired();
        _ = builder.Property(e => e.AcquisitionDate);
        _ = builder.Property(e => e.AcquisitionCost).HasPrecision(18, 4);
        _ = builder.Property(e => e.NetEquityAtAcquisition).HasPrecision(18, 4);
        _ = builder.Property(e => e.FairValueStepup).HasPrecision(18, 4);
        _ = builder.Property(e => e.GoodwillPolicy).HasMaxLength(16).IsRequired();
        _ = builder.Property(e => e.GoodwillAmortizationYears);
        _ = builder.Property(e => e.TaxRatePct).HasPrecision(7, 4);
        _ = builder.HasOne<GroupPerimeter>().WithMany().HasForeignKey(e => e.PerimeterId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.PerimeterId, e.Code }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}

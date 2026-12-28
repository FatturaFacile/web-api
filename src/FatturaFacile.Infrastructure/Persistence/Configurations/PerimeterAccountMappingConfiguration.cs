// <copyright file="PerimeterAccountMappingConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.GroupConsolidation;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PerimeterAccountMapping"/> to "cons_account_mappings".</summary>
public sealed class PerimeterAccountMappingConfiguration : IEntityTypeConfiguration<PerimeterAccountMapping>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PerimeterAccountMapping> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("cons_account_mappings");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.PerimeterId);
        _ = builder.Property(e => e.NodeId);
        _ = builder.Property(e => e.CounterpartyNodeId);
        _ = builder.Property(e => e.SourceAccountCode).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.GroupAccountCode).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.IcTag).HasMaxLength(30);
        _ = builder.HasOne<GroupPerimeter>().WithMany().HasForeignKey(e => e.PerimeterId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.PerimeterId });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}

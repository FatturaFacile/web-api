// <copyright file="DmsPreservationChainLinkConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DocumentManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="DmsPreservationChainLink"/> to the dms_preservation_chain_links table.</summary>
public sealed class DmsPreservationChainLinkConfiguration : IEntityTypeConfiguration<DmsPreservationChainLink>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<DmsPreservationChainLink> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("dms_preservation_chain_links");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Sequence);
        _ = builder.Property(e => e.PackageId);
        _ = builder.Property(e => e.PackageHash).HasMaxLength(128);
        _ = builder.Property(e => e.PreviousLinkHash).HasMaxLength(128);
        _ = builder.Property(e => e.LinkHash).HasMaxLength(128);
        _ = builder.Property(e => e.AnchoredBy);
        _ = builder.HasIndex(e => new { e.TenantId, e.Sequence }).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.PackageId }).IsUnique();
    }
}

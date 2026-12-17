// <copyright file="QmcEightDNcrConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.QualityMaintenance;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="QmcEightDNcr"/>.</summary>
public sealed class QmcEightDNcrConfiguration : IEntityTypeConfiguration<QmcEightDNcr>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<QmcEightDNcr> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("qmc_eight_d_ncr");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.EightDId);
        _ = builder.Property(e => e.NcrId);
        _ = builder.HasIndex(e => new { e.EightDId, e.NcrId }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(e => new { e.TenantId, e.NcrId });
    }
}

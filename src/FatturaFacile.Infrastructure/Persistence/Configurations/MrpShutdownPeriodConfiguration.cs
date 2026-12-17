// <copyright file="MrpShutdownPeriodConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.MrpPlanning;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="MrpShutdownPeriod"/>.</summary>
public sealed class MrpShutdownPeriodConfiguration : IEntityTypeConfiguration<MrpShutdownPeriod>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<MrpShutdownPeriod> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("mrp_shutdown_periods");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.SupplierId);
        _ = builder.Property(e => e.Country).HasMaxLength(2);
        _ = builder.Property(e => e.StartsOn);
        _ = builder.Property(e => e.EndsOn);
        _ = builder.Property(e => e.Label).HasMaxLength(120).IsRequired();
        _ = builder.HasIndex(e => new { e.TenantId, e.StartsOn });
    }
}

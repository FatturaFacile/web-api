// <copyright file="DunningExclusionConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DebtCollection;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="DunningExclusion"/> to the Laravel table "dc_exclusions".</summary>
public sealed class DunningExclusionConfiguration : IEntityTypeConfiguration<DunningExclusion>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<DunningExclusion> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("dc_exclusions");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CustomerId);
        _ = builder.Property(e => e.ReceivableItemId);
        _ = builder.Property(e => e.Type).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Reason).HasMaxLength(500).IsRequired();
        _ = builder.Property(e => e.Notes);
        _ = builder.Property(e => e.ReleasedAt);
        _ = builder.Property(e => e.ReleasedBy);
        _ = builder.Property(e => e.ReleaseNote);
        _ = builder.HasIndex(e => new { e.TenantId, e.CustomerId, e.ReleasedAt });
    }
}

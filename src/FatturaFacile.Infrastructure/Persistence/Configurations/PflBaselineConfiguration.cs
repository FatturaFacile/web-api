// <copyright file="PflBaselineConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ProjectManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PflBaseline"/>.</summary>
public sealed class PflBaselineConfiguration : IEntityTypeConfiguration<PflBaseline>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PflBaseline> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("pfl_baselines");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.ProjectId);
        _ = builder.Property(e => e.BaselineNumber);
        _ = builder.Property(e => e.Name).HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.CapturedAt);
        _ = builder.Property(e => e.CapturedBy);
        _ = builder.Property(e => e.Snapshot).IsRequired();
        _ = builder.HasIndex(e => new { e.TenantId, e.ProjectId, e.BaselineNumber }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}

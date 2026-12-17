// <copyright file="PrjWbsBaselineConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ProjectManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PrjWbsBaseline"/>.</summary>
public sealed class PrjWbsBaselineConfiguration : IEntityTypeConfiguration<PrjWbsBaseline>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PrjWbsBaseline> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("prj_wbs_baselines");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.ProjectId);
        _ = builder.Property(e => e.BaselineNumber);
        _ = builder.Property(e => e.Name).HasMaxLength(150).IsRequired();
        _ = builder.Property(e => e.CapturedAt);
        _ = builder.Property(e => e.CapturedBy);
        _ = builder.Property(e => e.Snapshot).IsRequired();
        _ = builder.HasIndex(e => new { e.TenantId, e.ProjectId });
    }
}

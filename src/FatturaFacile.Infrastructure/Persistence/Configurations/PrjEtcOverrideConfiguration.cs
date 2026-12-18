// <copyright file="PrjEtcOverrideConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ProjectManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PrjEtcOverride"/>.</summary>
public sealed class PrjEtcOverrideConfiguration : IEntityTypeConfiguration<PrjEtcOverride>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PrjEtcOverride> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("prj_etc_overrides");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.ProjectId);
        _ = builder.Property(e => e.WbsNodeId);
        _ = builder.Property(e => e.EstimateToComplete).HasPrecision(18, 4);
        _ = builder.Property(e => e.Reason).HasMaxLength(500);
        _ = builder.Property(e => e.SetBy);
        _ = builder.HasIndex(e => new { e.ProjectId, e.WbsNodeId });
    }
}

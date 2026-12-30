// <copyright file="GovRiskControlConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Governance;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="GovRiskControl"/> to "gov_risk_controls".</summary>
public sealed class GovRiskControlConfiguration : IEntityTypeConfiguration<GovRiskControl>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<GovRiskControl> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("gov_risk_controls");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.RiskId);
        _ = builder.Property(e => e.ControlId);
        _ = builder.HasOne<GovRisk>().WithMany().HasForeignKey(e => e.RiskId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<GovControl>().WithMany().HasForeignKey(e => e.ControlId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.RiskId, e.ControlId }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(e => new { e.TenantId, e.ControlId });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}

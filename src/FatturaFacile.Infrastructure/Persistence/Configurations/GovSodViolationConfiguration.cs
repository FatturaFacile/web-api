// <copyright file="GovSodViolationConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Governance;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="GovSodViolation"/> to "gov_sod_violations".</summary>
public sealed class GovSodViolationConfiguration : IEntityTypeConfiguration<GovSodViolation>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<GovSodViolation> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("gov_sod_violations");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.RuleId);
        _ = builder.Property(e => e.UserId);
        _ = builder.Property(e => e.DutyA).HasMaxLength(GovSodRule.DutyMaxLength).IsRequired();
        _ = builder.Property(e => e.DutyB).HasMaxLength(GovSodRule.DutyMaxLength).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.DetectedAt);
        _ = builder.Property(e => e.ResolvedAt);
        _ = builder.Property(e => e.ExceptionId);
        _ = builder.HasIndex(e => new { e.TenantId, e.Status });
        _ = builder.HasIndex(e => new { e.TenantId, e.UserId, e.RuleId });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}

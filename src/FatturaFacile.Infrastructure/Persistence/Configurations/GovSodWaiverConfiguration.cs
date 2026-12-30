// <copyright file="GovSodWaiverConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Governance;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="GovSodWaiver"/> to "gov_sod_exceptions".</summary>
public sealed class GovSodWaiverConfiguration : IEntityTypeConfiguration<GovSodWaiver>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<GovSodWaiver> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("gov_sod_exceptions");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.LockVersion).IsConcurrencyToken();
        _ = builder.Property(e => e.RuleId);
        _ = builder.Property(e => e.UserId);
        _ = builder.Property(e => e.Justification).HasMaxLength(GovRisk.TextMaxLength).IsRequired();
        _ = builder.Property(e => e.ApprovedBy);
        _ = builder.Property(e => e.ExpiresAt);
        _ = builder.Property(e => e.RevokedAt);
        _ = builder.HasIndex(e => new { e.TenantId, e.UserId, e.RuleId });
        _ = builder.HasIndex(e => new { e.TenantId, e.ExpiresAt });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}

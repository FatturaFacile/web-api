// <copyright file="CommissionRuleTierConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AgentCommissions;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="CommissionRuleTier"/> to the Laravel table "agc_commission_rule_tiers".
/// </summary>
public sealed class CommissionRuleTierConfiguration : IEntityTypeConfiguration<CommissionRuleTier>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CommissionRuleTier> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("agc_commission_rule_tiers");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.RuleId);
        _ = builder.Property(e => e.ThresholdFrom).HasPrecision(14, 2);
        _ = builder.Property(e => e.ThresholdTo).HasPrecision(14, 2);
        _ = builder.Property(e => e.Rate).HasPrecision(7, 4);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.RuleId });
    }
}

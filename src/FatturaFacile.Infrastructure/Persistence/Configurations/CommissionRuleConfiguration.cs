// <copyright file="CommissionRuleConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AgentCommissions;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="CommissionRule"/> to the Laravel table "agc_commission_rules". The agent, the category, the customer and
/// the zone are plain identifiers, as in the Laravel schema.
/// </summary>
public sealed class CommissionRuleConfiguration : IEntityTypeConfiguration<CommissionRule>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CommissionRule> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("agc_commission_rules");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.AgentProfileId);
        _ = builder.Property(e => e.Name).HasMaxLength(CommissionRule.NameMaxLength).IsRequired();
        _ = builder.Property(e => e.ProductCategoryId);
        _ = builder.Property(e => e.CustomerId);
        _ = builder.Property(e => e.ZoneId);
        _ = builder.Property(e => e.RateType).HasMaxLength(RateTypes.MaxLength).IsRequired();
        _ = builder.Property(e => e.Rate).HasPrecision(7, 4);
        _ = builder.Property(e => e.FixedAmount).HasPrecision(14, 2);
        _ = builder.Property(e => e.AccrualBasis).HasMaxLength(AccrualBases.MaxLength);
        _ = builder.Property(e => e.Priority);
        _ = builder.Property(e => e.ValidFrom);
        _ = builder.Property(e => e.ValidTo);
        _ = builder.Property(e => e.IsActive);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.AgentProfileId, e.IsActive });
    }
}

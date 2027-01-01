// <copyright file="CrmAccountHealthProfileConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CrmAccountHealthProfile"/> to "crm_customer_health_profiles".</summary>
public sealed class CrmAccountHealthProfileConfiguration : IEntityTypeConfiguration<CrmAccountHealthProfile>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CrmAccountHealthProfile> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("crm_customer_health_profiles");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.ChurnRiskIndicator).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.EvaluationMetrics).HasMaxLength(2000);
        _ = builder.Property(e => e.ActivityScore).HasPrecision(5, 2);
        _ = builder.Property(e => e.EngagementScore).HasPrecision(5, 2);
        _ = builder.Property(e => e.RevenueScore).HasPrecision(5, 2);
        _ = builder.Property(e => e.RiskScore).HasPrecision(5, 2);
        _ = builder.Property(e => e.HealthIndex).HasPrecision(5, 2);
        _ = builder.Property(e => e.OpenReceivableAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.OverdueReceivableAmount).HasPrecision(18, 2);
        _ = builder.HasIndex(e => new { e.TenantId, e.AccountId }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<CrmAccount>().WithMany().HasForeignKey(e => e.AccountId).OnDelete(DeleteBehavior.Cascade);
    }
}

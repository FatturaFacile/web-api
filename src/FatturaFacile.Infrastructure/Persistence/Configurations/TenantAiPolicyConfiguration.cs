// <copyright file="TenantAiPolicyConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AiGovernance;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Infrastructure.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="TenantAiPolicy"/> to the Laravel table "tenant_ai_policies": one policy per company.
/// </summary>
public sealed class TenantAiPolicyConfiguration : IEntityTypeConfiguration<TenantAiPolicy>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<TenantAiPolicy> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("tenant_ai_policies");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.IsAiEnabled);
        _ = builder.Property(e => e.DefaultRedactionMode).HasMaxLength(RedactionModes.MaxLength).IsRequired();
        _ = builder.Property(e => e.VaultTtlSeconds);
        _ = builder.Property(e => e.RequireHitlForAccounting);
        _ = builder.Property(e => e.RequireHitlForTax);
        _ = builder.Property(e => e.RequireHitlForHr);
        _ = builder.Property(e => e.ZeroDataRetentionEnforced);
        _ = builder.Property(e => e.AllowedRegions).HasJsonListConversion();
        _ = builder.Property(e => e.PiiEntityRulesJson);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => e.TenantId).IsUnique().HasFilter("deleted_at IS NULL").HasDatabaseName("tap_tenant_unique");
    }
}

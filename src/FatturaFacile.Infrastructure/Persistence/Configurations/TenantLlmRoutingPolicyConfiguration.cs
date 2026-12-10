// <copyright file="TenantLlmRoutingPolicyConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AiGovernance;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps the routing rules of the sovereign model router (table "tenant_llm_routing_policies").
/// </summary>
public sealed class TenantLlmRoutingPolicyConfiguration : IEntityTypeConfiguration<TenantLlmRoutingPolicy>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<TenantLlmRoutingPolicy> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("tenant_llm_routing_policies");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.DataSensitivityClass).HasMaxLength(DataSensitivityClasses.MaxLength).IsRequired();
        _ = builder.Property(e => e.FeatureModule).HasMaxLength(FeatureCodes.MaxLength);
        _ = builder.Property(e => e.PrimaryProvider).HasMaxLength(LlmProviders.MaxLength).IsRequired();
        _ = builder.Property(e => e.FallbackProvider).HasMaxLength(LlmProviders.MaxLength);
        _ = builder.Property(e => e.ModelName).HasMaxLength(TenantLlmRoutingPolicy.ModelNameMaxLength).IsRequired();
        _ = builder.Property(e => e.EndpointUrl).HasMaxLength(TenantLlmRoutingPolicy.EndpointMaxLength);
        _ = builder.Property(e => e.RegionCode).HasMaxLength(RegionCodes.MaxLength).IsRequired();
        _ = builder.Property(e => e.IsSovereignLocal);
        _ = builder.Property(e => e.ZeroDataRetention);
        _ = builder.Property(e => e.FallbackModelName).HasMaxLength(TenantLlmRoutingPolicy.ModelNameMaxLength);
        _ = builder.Property(e => e.FallbackEndpointUrl).HasMaxLength(TenantLlmRoutingPolicy.EndpointMaxLength);
        _ = builder.Property(e => e.FallbackRegionCode).HasMaxLength(RegionCodes.MaxLength);
        _ = builder.Property(e => e.FallbackZeroDataRetention);
        _ = builder.Property(e => e.EncryptedApiKey);
        _ = builder.Property(e => e.MaxTokensPerRequest);
        _ = builder.Property(e => e.TemperatureCap).HasPrecision(4, 2);
        _ = builder.Property(e => e.IsActive);
        _ = builder.Ignore(e => e.HasApiKey);
        _ = builder.Ignore(e => e.IsSovereign);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.DataSensitivityClass, e.IsActive }).HasDatabaseName("tlrp_class_idx");
    }
}

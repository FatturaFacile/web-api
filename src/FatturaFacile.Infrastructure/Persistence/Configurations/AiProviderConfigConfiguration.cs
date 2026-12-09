// <copyright file="AiProviderConfigConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AiCognitive;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="AiProviderConfig"/> to the Laravel table "ai_provider_configs". The credentials are stored protected by the
/// application layer.
/// </summary>
public sealed class AiProviderConfigConfiguration : IEntityTypeConfiguration<AiProviderConfig>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AiProviderConfig> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("ai_provider_configs");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Provider).HasMaxLength(AiProviders.MaxLength).IsRequired();
        _ = builder.Property(e => e.Label).HasMaxLength(AiProviderConfig.LabelMaxLength);
        _ = builder.Property(e => e.IsEnabled);
        _ = builder.Property(e => e.IsDefault);
        _ = builder.Property(e => e.Endpoint).HasMaxLength(AiProviderConfig.EndpointMaxLength);
        _ = builder.Property(e => e.Model).HasMaxLength(AiProviderConfig.ModelMaxLength);
        _ = builder.Property(e => e.LightModel).HasMaxLength(AiProviderConfig.ModelMaxLength);
        _ = builder.Property(e => e.EmbeddingModel).HasMaxLength(AiProviderConfig.ModelMaxLength);
        _ = builder.Property(e => e.CredentialsEncrypted);
        _ = builder.Property(e => e.MaxDataClassification).HasMaxLength(DataClassifications.MaxLength).IsRequired();
        _ = builder.Property(e => e.PiiMaskingEnabled);
        _ = builder.Property(e => e.LatencySlaMs);
        _ = builder.Property(e => e.MonthlyTokenBudget);
        _ = builder.Property(e => e.RateLimitPerMinute);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.Provider }).IsUnique().HasDatabaseName("aipc_tenant_provider_unique");
    }
}

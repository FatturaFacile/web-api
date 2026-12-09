// <copyright file="TenantAiSettingConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AiCognitive;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="TenantAiSetting"/> to the Laravel table "tenant_ai_settings".
/// </summary>
public sealed class TenantAiSettingConfiguration : IEntityTypeConfiguration<TenantAiSetting>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<TenantAiSetting> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("tenant_ai_settings");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.ExternalProvidersEnabled);
        _ = builder.Property(e => e.ChangedBy);
        _ = builder.Property(e => e.ChangedAt);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => e.TenantId);
    }
}

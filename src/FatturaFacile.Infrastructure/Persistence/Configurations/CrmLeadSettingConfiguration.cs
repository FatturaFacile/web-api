// <copyright file="CrmLeadSettingConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CrmLeadSetting"/> to "crm_lead_settings".</summary>
public sealed class CrmLeadSettingConfiguration : IEntityTypeConfiguration<CrmLeadSetting>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CrmLeadSetting> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("crm_lead_settings");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.DedupMode).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.DedupSimilarityMin).HasPrecision(4, 2);
        _ = builder.Property(e => e.DefaultCountry).HasMaxLength(2).IsRequired();
        _ = builder.HasIndex(e => e.TenantId).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}

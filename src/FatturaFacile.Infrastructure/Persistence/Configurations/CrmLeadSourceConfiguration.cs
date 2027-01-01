// <copyright file="CrmLeadSourceConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CrmLeadSource"/> to "crm_lead_sources".</summary>
public sealed class CrmLeadSourceConfiguration : IEntityTypeConfiguration<CrmLeadSource>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CrmLeadSource> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("crm_lead_sources");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Code).HasMaxLength(50).IsRequired();
        _ = builder.Property(e => e.Name).HasMaxLength(100).IsRequired();
        _ = builder.Property(e => e.Type).HasMaxLength(30).IsRequired().HasDefaultValue(CrmLeadSourceTypes.WebForm);
        _ = builder.Property(e => e.ApiKeyHash).HasMaxLength(64);
        _ = builder.Property(e => e.ApiKeyPrefix).HasMaxLength(20);
        _ = builder.Property(e => e.WebhookSecret).HasMaxLength(1000);
        _ = builder.Property(e => e.AllowedOrigins).HasMaxLength(6000);
        _ = builder.Property(e => e.FieldMapping).HasMaxLength(8000);
        _ = builder.Property(e => e.DefaultProductLine).HasMaxLength(100);
        _ = builder.HasIndex(e => new { e.TenantId, e.Code }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}

// <copyright file="CrmLeadWebhookEndpointConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CrmLeadWebhookEndpoint"/> to "crm_lead_webhook_endpoints".</summary>
public sealed class CrmLeadWebhookEndpointConfiguration : IEntityTypeConfiguration<CrmLeadWebhookEndpoint>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CrmLeadWebhookEndpoint> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("crm_lead_webhook_endpoints");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Name).HasMaxLength(150).IsRequired();
        _ = builder.Property(e => e.Provider).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Token).HasMaxLength(36).IsRequired();
        _ = builder.Property(e => e.Secret).HasMaxLength(1000).IsRequired();
        _ = builder.Property(e => e.DuplicateStrategy).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.FieldMap).HasMaxLength(8000);
        _ = builder.HasIndex(e => e.Token).IsUnique();
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<CrmLeadSource>().WithMany().HasForeignKey(e => e.LeadSourceId).OnDelete(DeleteBehavior.SetNull);
    }
}

// <copyright file="CrmLeadActivityEventConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CrmLeadActivityEvent"/> to "crm_lead_activity_events".</summary>
public sealed class CrmLeadActivityEventConfiguration : IEntityTypeConfiguration<CrmLeadActivityEvent>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CrmLeadActivityEvent> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("crm_lead_activity_events");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Type).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Metadata).HasMaxLength(8000);
        _ = builder.Property(e => e.ExternalId).HasMaxLength(191);
        _ = builder.HasIndex(e => new { e.TenantId, e.LeadId, e.OccurredAt });
        _ = builder.HasIndex(e => new { e.TenantId, e.LeadId, e.ExternalId }).IsUnique().HasFilter("external_id IS NOT NULL AND deleted_at IS NULL");
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<CrmLead>().WithMany().HasForeignKey(e => e.LeadId).OnDelete(DeleteBehavior.Cascade);
    }
}

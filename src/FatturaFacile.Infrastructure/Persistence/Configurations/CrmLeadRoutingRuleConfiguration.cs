// <copyright file="CrmLeadRoutingRuleConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CrmLeadRoutingRule"/> to "crm_lead_routing_rules".</summary>
public sealed class CrmLeadRoutingRuleConfiguration : IEntityTypeConfiguration<CrmLeadRoutingRule>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CrmLeadRoutingRule> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("crm_lead_routing_rules");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Name).HasMaxLength(150).IsRequired();
        _ = builder.Property(e => e.Conditions).HasMaxLength(8000);
        _ = builder.Property(e => e.Strategy).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.AssigneeUserIds).HasMaxLength(4000).IsRequired();
        _ = builder.HasIndex(e => new { e.TenantId, e.Priority });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}

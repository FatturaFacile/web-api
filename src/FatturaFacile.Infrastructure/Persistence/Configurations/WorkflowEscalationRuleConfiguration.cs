// <copyright file="WorkflowEscalationRuleConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Workflows;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="WorkflowEscalationRule"/>.</summary>
public sealed class WorkflowEscalationRuleConfiguration : IEntityTypeConfiguration<WorkflowEscalationRule>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<WorkflowEscalationRule> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        _ = builder.ToTable("workflow_escalation_rules");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Name).HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.ReminderHours);
        _ = builder.Property(e => e.EscalationHours);
        _ = builder.Property(e => e.EscalateToType).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.EscalateToId).HasMaxLength(255);
        _ = builder.Property(e => e.AutoAction).HasMaxLength(30).IsRequired();
        _ = builder.HasIndex(e => e.TenantId);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}

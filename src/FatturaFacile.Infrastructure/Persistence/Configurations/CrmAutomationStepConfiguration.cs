// <copyright file="CrmAutomationStepConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CrmAutomationStep"/> to "crm_automation_steps".</summary>
public sealed class CrmAutomationStepConfiguration : IEntityTypeConfiguration<CrmAutomationStep>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CrmAutomationStep> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("crm_automation_steps");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.StepType).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Subject).HasMaxLength(200);
        _ = builder.Property(e => e.Body).HasMaxLength(20000);
        _ = builder.HasIndex(e => new { e.SequenceId, e.Position });
        _ = builder.HasOne<CrmAutomationSequence>().WithMany().HasForeignKey(e => e.SequenceId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}

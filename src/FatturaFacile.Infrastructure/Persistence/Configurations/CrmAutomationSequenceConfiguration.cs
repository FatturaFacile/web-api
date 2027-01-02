// <copyright file="CrmAutomationSequenceConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CrmAutomationSequence"/> to "crm_automation_sequences".</summary>
public sealed class CrmAutomationSequenceConfiguration : IEntityTypeConfiguration<CrmAutomationSequence>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CrmAutomationSequence> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("crm_automation_sequences");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Name).HasMaxLength(150).IsRequired();
        _ = builder.Property(e => e.Entity).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.TriggerType).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.ExitConditions).HasMaxLength(200).IsRequired();
        _ = builder.HasIndex(e => new { e.TenantId, e.TriggerType });
        _ = builder.HasOne<CrmSegment>().WithMany().HasForeignKey(e => e.SegmentId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}

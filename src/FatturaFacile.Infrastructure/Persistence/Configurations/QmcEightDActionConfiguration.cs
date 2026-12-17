// <copyright file="QmcEightDActionConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.QualityMaintenance;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="QmcEightDAction"/>.</summary>
public sealed class QmcEightDActionConfiguration : IEntityTypeConfiguration<QmcEightDAction>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<QmcEightDAction> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("qmc_eight_d_actions");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.EightDId);
        _ = builder.Property(e => e.Discipline);
        _ = builder.Property(e => e.Type).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Title).HasMaxLength(250).IsRequired();
        _ = builder.Property(e => e.Description).HasMaxLength(5000);
        _ = builder.Property(e => e.AssigneeId);
        _ = builder.Property(e => e.TargetDate);
        _ = builder.Property(e => e.CompletedAt);
        _ = builder.Property(e => e.EvidenceDocumentId);
        _ = builder.Property(e => e.EvidenceNotes).HasMaxLength(5000);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.CapaActionId);
        _ = builder.Property(e => e.CreatedByUserId);
        _ = builder.HasIndex(e => new { e.TenantId, e.EightDId });
        _ = builder.HasIndex(e => new { e.TenantId, e.Status });
    }
}

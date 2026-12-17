// <copyright file="QualityCapaActionConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Quality;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="QualityCapaAction"/>.</summary>
public sealed class QualityCapaActionConfiguration : IEntityTypeConfiguration<QualityCapaAction>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<QualityCapaAction> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("qms_capa_actions");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.NonconformityId);
        _ = builder.Property(e => e.Number).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.Type).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Title).HasMaxLength(190).IsRequired();
        _ = builder.Property(e => e.Description).HasMaxLength(4000);
        _ = builder.Property(e => e.OwnerId);
        _ = builder.Property(e => e.DueDate);
        _ = builder.Property(e => e.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.CompletedAt);
        _ = builder.Property(e => e.CompletedBy);
        _ = builder.Property(e => e.EffectivenessCheckDueDate);
        _ = builder.Property(e => e.EffectivenessCheckedAt);
        _ = builder.Property(e => e.EffectivenessCheckedBy);
        _ = builder.Property(e => e.EffectivenessResult).HasMaxLength(30);
        _ = builder.Property(e => e.EffectivenessNotes).HasMaxLength(4000);
        _ = builder.Property(e => e.RootCauseAnalysisId);
        _ = builder.Property(e => e.FollowUpOfId);
        _ = builder.Property(e => e.ImplementationNotes).HasMaxLength(4000);
        _ = builder.Property(e => e.VerificationCriteria).HasMaxLength(4000);
        _ = builder.Property(e => e.VerificationDelayDays);
        _ = builder.HasIndex(e => new { e.TenantId, e.Number }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(e => new { e.TenantId, e.NonconformityId });
    }
}

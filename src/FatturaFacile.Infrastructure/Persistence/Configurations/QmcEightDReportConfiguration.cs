// <copyright file="QmcEightDReportConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.QualityMaintenance;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="QmcEightDReport"/>.</summary>
public sealed class QmcEightDReportConfiguration : IEntityTypeConfiguration<QmcEightDReport>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<QmcEightDReport> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("qmc_eight_d_reports");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Number).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.Title).HasMaxLength(250).IsRequired();
        _ = builder.Property(e => e.Origin).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Kind).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.CurrentDiscipline);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.LeaderId);
        _ = builder.Property(e => e.TargetDate);
        _ = builder.Property(e => e.Team);
        _ = builder.Property(e => e.Problem);
        _ = builder.Property(e => e.Containment);
        _ = builder.Property(e => e.RootCause);
        _ = builder.Property(e => e.CorrectiveNotes).HasMaxLength(10000);
        _ = builder.Property(e => e.ValidationNotes).HasMaxLength(10000);
        _ = builder.Property(e => e.Prevention);
        _ = builder.Property(e => e.Closure);
        _ = builder.Property(e => e.EffectivenessVerifiedAt);
        _ = builder.Property(e => e.EffectivenessResult).HasMaxLength(20);
        _ = builder.Property(e => e.EffectivenessNotes).HasMaxLength(5000);
        _ = builder.Property(e => e.OpenedBy);
        _ = builder.Property(e => e.ClosedAt);
        _ = builder.Property(e => e.CancelledAt);
        _ = builder.Property(e => e.CancelReason).HasMaxLength(2000);
        _ = builder.HasIndex(e => new { e.TenantId, e.Number }).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.Status });
    }
}

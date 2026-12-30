// <copyright file="AlertIncidentConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Observability;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="AlertIncident"/> to "observability_alert_incidents".</summary>
public sealed class AlertIncidentConfiguration : IEntityTypeConfiguration<AlertIncident>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AlertIncident> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("observability_alert_incidents");
        _ = builder.HasKey(e => e.Id);
        _ = builder.Property(e => e.Id).ValueGeneratedNever();
        _ = builder.Property(e => e.Title).HasMaxLength(190).IsRequired();
        _ = builder.Property(e => e.Metric).HasMaxLength(40);
        _ = builder.Property(e => e.Severity).HasMaxLength(12).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(16).IsRequired();
        _ = builder.Property(e => e.Component).HasMaxLength(40);
        _ = builder.Property(e => e.PublicTitle).HasMaxLength(190);
        _ = builder.Property(e => e.PublicMessage).HasMaxLength(4000);
        _ = builder.Property(e => e.AcknowledgedBy).HasMaxLength(190);
        _ = builder.HasIndex(e => new { e.RuleId, e.Status }).HasDatabaseName("obs_incident_rule_status_idx");
        _ = builder.HasIndex(e => new { e.Status, e.Severity }).HasDatabaseName("obs_incident_status_severity_idx");
        _ = builder.HasIndex(e => e.OpenedAt).HasDatabaseName("obs_incident_opened_idx");
    }
}

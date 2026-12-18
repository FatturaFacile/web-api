// <copyright file="HrClockEventConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ClockEvent"/>.</summary>
public sealed class HrClockEventConfiguration : IEntityTypeConfiguration<ClockEvent>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ClockEvent> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("hr_time_clock_events");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.UserId);
        _ = builder.Property(e => e.OccurredAt);
        _ = builder.Property(e => e.EventType).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Source).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Note);
        _ = builder.Property(e => e.GpsLat).HasPrecision(10, 7);
        _ = builder.Property(e => e.GpsLng).HasPrecision(10, 7);
        _ = builder.Property(e => e.GeolocationConsentAt);
        _ = builder.Property(e => e.AmendedFromId);
        _ = builder.Property(e => e.SourceDevice).HasMaxLength(100);
        _ = builder.Property(e => e.WorkLocation).HasMaxLength(16);
        _ = builder.Property(e => e.WorkLocationNote).HasMaxLength(255);
        _ = builder.Property(e => e.VoidedAt);
        _ = builder.Property(e => e.VoidedByUserId);
        _ = builder.Property(e => e.VoidReason);
        _ = builder.Ignore(e => e.IsVoided);
        _ = builder.HasIndex(e => new { e.TenantId, e.UserId, e.OccurredAt });
        _ = builder.HasIndex(e => new { e.TenantId, e.OccurredAt });
    }
}

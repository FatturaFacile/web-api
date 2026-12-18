// <copyright file="AttCorrectionConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Attendance;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="AttCorrection"/>.</summary>
public sealed class AttCorrectionConfiguration : IEntityTypeConfiguration<AttCorrection>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AttCorrection> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("att_corrections");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.UserId);
        _ = builder.Property(e => e.WorkDate);
        _ = builder.Property(e => e.RequestedEventType).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.RequestedTimestamp);
        _ = builder.Property(e => e.RequestedDurationMinutes);
        _ = builder.Property(e => e.RequestedWorkMode).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.ReasonCode).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.Notes).HasMaxLength(2000);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.RequestedByUserId);
        _ = builder.Property(e => e.ReviewedByUserId);
        _ = builder.Property(e => e.ReviewedAt);
        _ = builder.Property(e => e.RejectionReason).HasMaxLength(1000);
        _ = builder.Property(e => e.ResultingEventId);
        _ = builder.HasIndex(e => new { e.TenantId, e.UserId, e.WorkDate });
        _ = builder.HasIndex(e => new { e.TenantId, e.Status });
    }
}

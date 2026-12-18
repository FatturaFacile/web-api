// <copyright file="HrTimeAuditRecordConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="TimeAuditRecord"/>.</summary>
public sealed class HrTimeAuditRecordConfiguration : IEntityTypeConfiguration<TimeAuditRecord>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<TimeAuditRecord> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("hr_time_audit_entries");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.UserId);
        _ = builder.Property(e => e.EntityType).HasMaxLength(60).IsRequired();
        _ = builder.Property(e => e.EntityId);
        _ = builder.Property(e => e.Action).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.BeforeValues);
        _ = builder.Property(e => e.AfterValues);
        _ = builder.Property(e => e.Reason);
        _ = builder.Property(e => e.ActorId);
        _ = builder.Property(e => e.ActorName).HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.OccurredAt);
        _ = builder.Property(e => e.RecordHash).HasMaxLength(64);
        _ = builder.Property(e => e.PrevHash).HasMaxLength(64);
        _ = builder.HasIndex(e => new { e.TenantId, e.OccurredAt });
        _ = builder.HasIndex(e => new { e.TenantId, e.UserId, e.OccurredAt });
    }
}

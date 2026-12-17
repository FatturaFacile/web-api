// <copyright file="QualityAuditConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Quality;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="QualityAudit"/>.</summary>
public sealed class QualityAuditConfiguration : IEntityTypeConfiguration<QualityAudit>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<QualityAudit> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("qms_audits");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Number).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.Title).HasMaxLength(190).IsRequired();
        _ = builder.Property(e => e.Scope).HasMaxLength(4000);
        _ = builder.Property(e => e.AuditType).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.PlannedDate);
        _ = builder.Property(e => e.PerformedDate);
        _ = builder.Property(e => e.LeadAuditorId);
        _ = builder.Property(e => e.Auditee).HasMaxLength(190);
        _ = builder.Property(e => e.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Summary).HasMaxLength(4000);
        _ = builder.HasIndex(e => new { e.TenantId, e.Number }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}

// <copyright file="QualityAuditFindingConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Quality;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="QualityAuditFinding"/>.</summary>
public sealed class QualityAuditFindingConfiguration : IEntityTypeConfiguration<QualityAuditFinding>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<QualityAuditFinding> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("qms_audit_findings");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.AuditId);
        _ = builder.Property(e => e.ChecklistItemId);
        _ = builder.Property(e => e.Number).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.Classification).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Description).HasMaxLength(4000).IsRequired();
        _ = builder.Property(e => e.NonconformityId);
        _ = builder.Property(e => e.Status).HasMaxLength(30).IsRequired();
        _ = builder.HasIndex(e => new { e.TenantId, e.Number }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(e => new { e.TenantId, e.AuditId });
        _ = builder.HasIndex(e => new { e.TenantId, e.NonconformityId });
    }
}

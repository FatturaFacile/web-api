// <copyright file="QualityAuditChecklistItemConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Quality;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="QualityAuditChecklistItem"/>.</summary>
public sealed class QualityAuditChecklistItemConfiguration : IEntityTypeConfiguration<QualityAuditChecklistItem>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<QualityAuditChecklistItem> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("qms_audit_checklist_items");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.AuditId);
        _ = builder.Property(e => e.Position);
        _ = builder.Property(e => e.Clause).HasMaxLength(60);
        _ = builder.Property(e => e.Requirement).HasMaxLength(2000).IsRequired();
        _ = builder.Property(e => e.Result).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Notes).HasMaxLength(4000);
        _ = builder.HasIndex(e => new { e.TenantId, e.AuditId });
    }
}

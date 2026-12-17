// <copyright file="PrjAuditEntryConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ProjectManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PrjAuditEntry"/>.</summary>
public sealed class PrjAuditEntryConfiguration : IEntityTypeConfiguration<PrjAuditEntry>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PrjAuditEntry> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("prj_audit_entries");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.ProjectId);
        _ = builder.Property(e => e.ActorUserId);
        _ = builder.Property(e => e.EventType).HasMaxLength(100).IsRequired();
        _ = builder.Property(e => e.Description).HasMaxLength(1000).IsRequired();
        _ = builder.Property(e => e.BeforeState);
        _ = builder.Property(e => e.AfterState);
        _ = builder.HasIndex(e => new { e.TenantId, e.ProjectId, e.CreatedAt });
    }
}

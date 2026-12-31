// <copyright file="GovFindingConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Governance;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="GovFinding"/> to "gov_findings".</summary>
public sealed class GovFindingConfiguration : IEntityTypeConfiguration<GovFinding>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<GovFinding> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("gov_findings");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.LockVersion).IsConcurrencyToken();
        _ = builder.Property(e => e.AuditId);
        _ = builder.Property(e => e.ControlId);
        _ = builder.Property(e => e.RiskId);
        _ = builder.Property(e => e.Code).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Source).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Title).HasMaxLength(GovRisk.TitleMaxLength).IsRequired();
        _ = builder.Property(e => e.Description).HasMaxLength(GovRisk.TextMaxLength);
        _ = builder.Property(e => e.Severity).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Recommendation).HasMaxLength(GovRisk.TextMaxLength);
        _ = builder.Property(e => e.OwnerId);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.AcceptedReason).HasMaxLength(GovRisk.TextMaxLength);
        _ = builder.Property(e => e.AcceptedAt);
        _ = builder.Property(e => e.AcceptedBy);
        _ = builder.Property(e => e.ClosedAt);
        _ = builder.Property(e => e.ClosedBy);
        _ = builder.Property(e => e.ClosureNotes).HasMaxLength(GovRisk.TextMaxLength);
        _ = builder.HasOne<GovAudit>().WithMany().HasForeignKey(e => e.AuditId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasOne<GovControl>().WithMany().HasForeignKey(e => e.ControlId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasOne<GovRisk>().WithMany().HasForeignKey(e => e.RiskId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(e => new { e.TenantId, e.Code }).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.Status });
        _ = builder.HasIndex(e => new { e.TenantId, e.AuditId });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}

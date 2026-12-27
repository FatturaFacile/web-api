// <copyright file="GovAuditConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Governance;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="GovAudit"/> to "gov_audits".</summary>
public sealed class GovAuditConfiguration : IEntityTypeConfiguration<GovAudit>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<GovAudit> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("gov_audits");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.LockVersion).IsConcurrencyToken();
        _ = builder.Property(e => e.AuditPlanId);
        _ = builder.Property(e => e.Code).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Title).HasMaxLength(GovRisk.TitleMaxLength).IsRequired();
        _ = builder.Property(e => e.AuditType).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Scope).HasMaxLength(GovRisk.TextMaxLength).IsRequired();
        _ = builder.Property(e => e.Objectives).HasMaxLength(GovRisk.TextMaxLength);
        _ = builder.Property(e => e.LeadAuditorId);
        _ = builder.Property(e => e.TeamMemberIds)
            .HasConversion(
                ids => JsonSerializer.Serialize(ids, JsonSerializerOptions.Default),
                json => JsonSerializer.Deserialize<List<Guid>>(json, JsonSerializerOptions.Default) ?? new List<Guid>(),
                new ValueComparer<IList<Guid>>(
                    (left, right) => left!.SequenceEqual(right!),
                    ids => ids.Aggregate(0, (hash, id) => HashCode.Combine(hash, id)),
                    ids => ids.ToList()));
        _ = builder.Property(e => e.PlannedStart);
        _ = builder.Property(e => e.PlannedEnd);
        _ = builder.Property(e => e.ActualStart);
        _ = builder.Property(e => e.ActualEnd);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Conclusion).HasMaxLength(GovRisk.TextMaxLength);
        _ = builder.HasOne<GovAuditPlan>().WithMany().HasForeignKey(e => e.AuditPlanId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(e => new { e.TenantId, e.Code }).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.Status });
        _ = builder.HasIndex(e => new { e.TenantId, e.AuditPlanId });
        _ = builder.HasIndex(e => new { e.TenantId, e.PlannedStart });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}

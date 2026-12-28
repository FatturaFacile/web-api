// <copyright file="GovActionConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Governance;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="GovAction"/> to "gov_actions".</summary>
public sealed class GovActionConfiguration : IEntityTypeConfiguration<GovAction>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<GovAction> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("gov_actions");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.LockVersion).IsConcurrencyToken();
        _ = builder.Property(e => e.FindingId);
        _ = builder.Property(e => e.Code).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Title).HasMaxLength(GovRisk.TitleMaxLength).IsRequired();
        _ = builder.Property(e => e.Description).HasMaxLength(GovRisk.TextMaxLength);
        _ = builder.Property(e => e.OwnerId);
        _ = builder.Property(e => e.DueDate);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.CompletedAt);
        _ = builder.Property(e => e.CompletedBy);
        _ = builder.Property(e => e.CompletionNotes).HasMaxLength(GovRisk.TextMaxLength);
        _ = builder.Property(e => e.VerifiedAt);
        _ = builder.Property(e => e.VerifiedBy);
        _ = builder.Property(e => e.VerificationNotes).HasMaxLength(GovRisk.TextMaxLength);
        _ = builder.HasOne<GovFinding>().WithMany().HasForeignKey(e => e.FindingId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.Code }).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.FindingId });
        _ = builder.HasIndex(e => new { e.TenantId, e.OwnerId });
        _ = builder.HasIndex(e => new { e.TenantId, e.Status, e.DueDate });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}

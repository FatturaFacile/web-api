// <copyright file="GovRiskConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Governance;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="GovRisk"/> to "gov_risks".</summary>
public sealed class GovRiskConfiguration : IEntityTypeConfiguration<GovRisk>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<GovRisk> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("gov_risks");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.LockVersion).IsConcurrencyToken();
        _ = builder.Property(e => e.Code).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Title).HasMaxLength(GovRisk.TitleMaxLength).IsRequired();
        _ = builder.Property(e => e.Description).HasMaxLength(GovRisk.TextMaxLength);
        _ = builder.Property(e => e.Category).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Likelihood);
        _ = builder.Property(e => e.Impact);
        _ = builder.Property(e => e.InherentScore);
        _ = builder.Property(e => e.ResidualLikelihood);
        _ = builder.Property(e => e.ResidualImpact);
        _ = builder.Property(e => e.ResidualScore);
        _ = builder.Property(e => e.Treatment).HasMaxLength(20);
        _ = builder.Property(e => e.TreatmentNotes).HasMaxLength(GovRisk.TextMaxLength);
        _ = builder.Property(e => e.OwnerId);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.NextReviewDate);
        _ = builder.Property(e => e.ClosedAt);
        _ = builder.HasIndex(e => new { e.TenantId, e.Code }).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.Status });
        _ = builder.HasIndex(e => new { e.TenantId, e.Category });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}

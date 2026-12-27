// <copyright file="GovObligationConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Governance;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="GovObligation"/> to "gov_obligations".</summary>
public sealed class GovObligationConfiguration : IEntityTypeConfiguration<GovObligation>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<GovObligation> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("gov_obligations");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.LockVersion).IsConcurrencyToken();
        _ = builder.Property(e => e.TemplateKey).HasMaxLength(60);
        _ = builder.Property(e => e.Framework).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Jurisdiction).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.Title).HasMaxLength(GovRisk.TitleMaxLength).IsRequired();
        _ = builder.Property(e => e.Description).HasMaxLength(GovRisk.TextMaxLength);
        _ = builder.Property(e => e.LegalReference).HasMaxLength(GovRisk.TitleMaxLength);
        _ = builder.Property(e => e.Recurrence).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.DueDate);
        _ = builder.Property(e => e.ReminderDays);
        _ = builder.Property(e => e.OwnerId);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.LastCompletedAt);
        _ = builder.Property(e => e.LastCompletedBy);
        _ = builder.Property(e => e.EvidenceDocumentId);
        _ = builder.Property(e => e.Notes).HasMaxLength(GovRisk.TextMaxLength);
        _ = builder.HasIndex(e => new { e.TenantId, e.TemplateKey }).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.Status });
        _ = builder.HasIndex(e => new { e.TenantId, e.DueDate });
        _ = builder.HasIndex(e => new { e.TenantId, e.Framework });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}

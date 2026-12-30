// <copyright file="GovControlConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Governance;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="GovControl"/> to "gov_controls".</summary>
public sealed class GovControlConfiguration : IEntityTypeConfiguration<GovControl>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<GovControl> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("gov_controls");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.LockVersion).IsConcurrencyToken();
        _ = builder.Property(e => e.Code).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Title).HasMaxLength(GovRisk.TitleMaxLength).IsRequired();
        _ = builder.Property(e => e.Description).HasMaxLength(GovRisk.TextMaxLength);
        _ = builder.Property(e => e.ControlType).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Frequency).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.FrameworkReference).HasMaxLength(GovControl.FrameworkReferenceMaxLength);
        _ = builder.Property(e => e.OwnerId);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.LastTestedAt);
        _ = builder.Property(e => e.LastTestResult).HasMaxLength(20);
        _ = builder.Property(e => e.NextTestDueDate);
        _ = builder.HasIndex(e => new { e.TenantId, e.Code }).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.Status });
        _ = builder.HasIndex(e => new { e.TenantId, e.NextTestDueDate });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}

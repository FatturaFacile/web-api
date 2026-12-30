// <copyright file="AppliedTerminologyPresetConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Mapping of <see cref="AppliedTerminologyPreset"/>.</summary>
public sealed class AppliedTerminologyPresetConfiguration : IEntityTypeConfiguration<AppliedTerminologyPreset>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AppliedTerminologyPreset> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("applied_terminology_presets");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.VerticalCode).HasMaxLength(60).IsRequired();
        _ = builder.Property(e => e.AppliedByUserId);
        _ = builder.Property(e => e.OverwriteManualOverrides);
        _ = builder.Property(e => e.AppliedJson).IsRequired();
        _ = builder.Property(e => e.SkippedJson).IsRequired();
        _ = builder.Property(e => e.OverwrittenJson).IsRequired();
        _ = builder.Property(e => e.VersionHash).HasMaxLength(64).IsRequired();
        _ = builder.Property(e => e.AppliedAt);
        _ = builder.Property(e => e.RolledBackAt);
        _ = builder.Property(e => e.RolledBackByUserId);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.VerticalCode });
    }
}

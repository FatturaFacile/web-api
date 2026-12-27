// <copyright file="TranslationBundleManifestConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Mapping of <see cref="TranslationBundleManifest"/>.</summary>
public sealed class TranslationBundleManifestConfiguration : IEntityTypeConfiguration<TranslationBundleManifest>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<TranslationBundleManifest> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("translation_bundle_manifests");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Locale).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.ManifestJson).IsRequired();
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.Locale });
    }
}

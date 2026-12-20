// <copyright file="OcrConfigurationConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.OcrExtraction;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="OcrConfiguration"/> to the ocr_configurations table.</summary>
public sealed class OcrConfigurationConfiguration : IEntityTypeConfiguration<OcrConfiguration>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<OcrConfiguration> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("ocr_configurations");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.PrimaryProvider).HasMaxLength(40);
        _ = builder.Property(e => e.FallbackProvider).HasMaxLength(40);
        _ = builder.Property(e => e.ProviderSettingsJson);
        _ = builder.Property(e => e.AutoConfirmConfidenceThreshold).HasPrecision(5, 2);
        _ = builder.Property(e => e.AutoConfirmEnabled);
        _ = builder.Property(e => e.InboundEmailToken).HasMaxLength(64);
        _ = builder.HasIndex(e => e.TenantId);
        _ = builder.HasIndex(e => e.InboundEmailToken);
    }
}

// <copyright file="PreservationItemConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DocumentTrust;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PreservationItem"/> to the preservation_items table.</summary>
public sealed class PreservationItemConfiguration : IEntityTypeConfiguration<PreservationItem>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PreservationItem> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("preservation_items");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.PackageId);
        _ = builder.Property(e => e.Sequence);
        _ = builder.Property(e => e.DocumentClass).HasMaxLength(40);
        _ = builder.Property(e => e.SourceType).HasMaxLength(60);
        _ = builder.Property(e => e.SourceId);
        _ = builder.Property(e => e.FileName).HasMaxLength(255);
        _ = builder.Property(e => e.MimeType).HasMaxLength(190);
        _ = builder.Property(e => e.SizeBytes);
        _ = builder.Property(e => e.Sha256).HasMaxLength(64);
        _ = builder.Property(e => e.StoragePath).HasMaxLength(500);
        _ = builder.Property(e => e.DocumentType).HasMaxLength(100);
        _ = builder.Property(e => e.DocumentDate);
        _ = builder.Property(e => e.DocumentNumber).HasMaxLength(100);
        _ = builder.Property(e => e.CounterpartName).HasMaxLength(255);
        _ = builder.Property(e => e.CounterpartVatNumber).HasMaxLength(40);
        _ = builder.Property(e => e.OwnVatNumber).HasMaxLength(40);
        _ = builder.Property(e => e.MetadataJson);
        _ = builder.HasIndex(e => new { e.TenantId, e.PackageId, e.Sequence });
        _ = builder.HasIndex(e => new { e.TenantId, e.Sha256 });
    }
}

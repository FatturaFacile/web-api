// <copyright file="DmsBlobConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DocumentManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="DmsBlob"/> to the dms_blobs table.</summary>
public sealed class DmsBlobConfiguration : IEntityTypeConfiguration<DmsBlob>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<DmsBlob> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("dms_blobs");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.StoragePath).HasMaxLength(500);
        _ = builder.Property(e => e.Sha256).HasMaxLength(64);
        _ = builder.Property(e => e.SizeBytes);
        _ = builder.Property(e => e.EncryptedSizeBytes);
        _ = builder.Property(e => e.Algorithm).HasMaxLength(30);
        _ = builder.Property(e => e.KeyVersion);
        _ = builder.HasIndex(e => e.Sha256);
        _ = builder.HasIndex(e => e.TenantId);
    }
}

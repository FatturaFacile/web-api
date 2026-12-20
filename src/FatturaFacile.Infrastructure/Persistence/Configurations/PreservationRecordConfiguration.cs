// <copyright file="PreservationRecordConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DocumentTrust;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PreservationRecord"/> to the preservation_records table.</summary>
public sealed class PreservationRecordConfiguration : IEntityTypeConfiguration<PreservationRecord>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PreservationRecord> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("preservation_records");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.DocumentId);
        _ = builder.Property(e => e.DocumentType).HasMaxLength(60);
        _ = builder.Property(e => e.Provider).HasMaxLength(60);
        _ = builder.Property(e => e.Status).HasMaxLength(30);
        _ = builder.Property(e => e.Reference).HasMaxLength(190);
        _ = builder.Property(e => e.ContentSha256).HasMaxLength(64);
        _ = builder.HasIndex(e => new { e.TenantId, e.DocumentId });
    }
}

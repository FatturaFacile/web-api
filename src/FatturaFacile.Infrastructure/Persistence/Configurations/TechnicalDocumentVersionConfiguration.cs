// <copyright file="TechnicalDocumentVersionConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Plm;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="TechnicalDocumentVersion"/> to plm_document_versions.</summary>
public sealed class TechnicalDocumentVersionConfiguration : IEntityTypeConfiguration<TechnicalDocumentVersion>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<TechnicalDocumentVersion> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("plm_document_versions");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.DocumentId);
        _ = builder.Property(e => e.Version);
        _ = builder.Property(e => e.FileName).HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.Extension).HasMaxLength(12).IsRequired();
        _ = builder.Property(e => e.MimeType).HasMaxLength(120);
        _ = builder.Property(e => e.SizeBytes);
        _ = builder.Property(e => e.ChecksumSha256).HasMaxLength(64).IsRequired();
        _ = builder.Property(e => e.StoragePath).HasMaxLength(500).IsRequired();
        _ = builder.Property(e => e.ChangeNote).HasMaxLength(2000);
        _ = builder.HasIndex(e => new { e.DocumentId, e.Version }).IsUnique();
    }
}

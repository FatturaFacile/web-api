// <copyright file="DmsDocumentVersionConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DocumentManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="DmsDocumentVersion"/> to the dms_document_versions table.</summary>
public sealed class DmsDocumentVersionConfiguration : IEntityTypeConfiguration<DmsDocumentVersion>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<DmsDocumentVersion> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("dms_document_versions");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.DocumentId);
        _ = builder.Property(e => e.VersionNumber);
        _ = builder.Property(e => e.BlobId);
        _ = builder.Property(e => e.AttachmentId);
        _ = builder.Property(e => e.OriginalName).HasMaxLength(255);
        _ = builder.Property(e => e.MimeType).HasMaxLength(150);
        _ = builder.Property(e => e.SizeBytes);
        _ = builder.Property(e => e.Sha256).HasMaxLength(64);
        _ = builder.Property(e => e.Comment).HasMaxLength(500);
        _ = builder.Property(e => e.UploadedBy);
        _ = builder.Property(e => e.Source).HasMaxLength(30);
        _ = builder.Property(e => e.IsLocked);
        _ = builder.Property(e => e.SignatureEnvelopeId).HasMaxLength(100);
        _ = builder.Property(e => e.RestoredFromVersion);
        _ = builder.Property(e => e.CaptureMetadataJson);
        _ = builder.HasOne<DmsDocument>().WithMany().HasForeignKey(e => e.DocumentId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<DmsBlob>().WithMany().HasForeignKey(e => e.BlobId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(e => new { e.DocumentId, e.VersionNumber });
        _ = builder.HasIndex(e => e.Sha256);
        _ = builder.HasIndex(e => e.TenantId);
    }
}

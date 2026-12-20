// <copyright file="OcrExtractionJobConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DocumentManagement;
using FatturaFacile.Domain.OcrExtraction;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="OcrExtractionJob"/> to the ocr_extraction_jobs table.</summary>
public sealed class OcrExtractionJobConfiguration : IEntityTypeConfiguration<OcrExtractionJob>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<OcrExtractionJob> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("ocr_extraction_jobs");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.DmsDocumentId);
        _ = builder.Property(e => e.Status).HasMaxLength(30);
        _ = builder.Property(e => e.SourceChannel).HasMaxLength(20);
        _ = builder.Property(e => e.DocumentCategory).HasMaxLength(40);
        _ = builder.Property(e => e.ExtractionMethod).HasMaxLength(30);
        _ = builder.Property(e => e.OcrProviderUsed).HasMaxLength(40);
        _ = builder.Property(e => e.OverallConfidenceScore).HasPrecision(5, 2);
        _ = builder.Property(e => e.LlmTokensUsed);
        _ = builder.Property(e => e.VendorId);
        _ = builder.Property(e => e.FailureReason).HasMaxLength(500);
        _ = builder.Property(e => e.ConfirmedByUserId);
        _ = builder.Property(e => e.ConfirmedAt);
        _ = builder.Property(e => e.ResultingEntityType).HasMaxLength(60);
        _ = builder.Property(e => e.ResultingEntityId);
        _ = builder.Property(e => e.RejectionReason).HasMaxLength(500);
        _ = builder.Property(e => e.ExtractedJson);
        _ = builder.Property(e => e.DraftJson);
        _ = builder.Property(e => e.ReviewedJson);
        _ = builder.Property(e => e.ClientReference).HasMaxLength(120);
        _ = builder.Property(e => e.Device).HasMaxLength(120);
        _ = builder.Property(e => e.CapturedAt);
        _ = builder.Property(e => e.SourceReference).HasMaxLength(300);
        _ = builder.Property(e => e.SenderEmail).HasMaxLength(255);
        _ = builder.Property(e => e.Attempts);
        _ = builder.HasOne<DmsDocument>().WithMany().HasForeignKey(e => e.DmsDocumentId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.Status });
        _ = builder.HasIndex(e => e.DmsDocumentId);
        _ = builder.HasIndex(e => new { e.TenantId, e.ClientReference });
        _ = builder.HasIndex(e => new { e.TenantId, e.SourceReference });
    }
}

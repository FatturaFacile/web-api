// <copyright file="DmsOcrJobConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DocumentManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="DmsOcrJob"/> to the dms_ocr_jobs table.</summary>
public sealed class DmsOcrJobConfiguration : IEntityTypeConfiguration<DmsOcrJob>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<DmsOcrJob> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("dms_ocr_jobs");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.DocumentId);
        _ = builder.Property(e => e.DocumentVersionId);
        _ = builder.Property(e => e.Status).HasMaxLength(20);
        _ = builder.Property(e => e.Engine).HasMaxLength(50);
        _ = builder.Property(e => e.PageCount);
        _ = builder.Property(e => e.Confidence).HasPrecision(5, 2);
        _ = builder.Property(e => e.TextContent);
        _ = builder.Property(e => e.FailureReason).HasMaxLength(500);
        _ = builder.Property(e => e.Attempts);
        _ = builder.Property(e => e.StartedAt);
        _ = builder.Property(e => e.FinishedAt);
        _ = builder.HasOne<DmsDocument>().WithMany().HasForeignKey(e => e.DocumentId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<DmsDocumentVersion>().WithMany().HasForeignKey(e => e.DocumentVersionId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => e.DocumentVersionId);
        _ = builder.HasIndex(e => e.DocumentId);
        _ = builder.HasIndex(e => e.TenantId);
    }
}

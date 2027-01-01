// <copyright file="SupplierDocumentSubmissionConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.SupplierPortals;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.SupplierPortals;

/// <summary>Maps <see cref="SupplierDocumentSubmission"/> to "sp_document_submissions".</summary>
public sealed class SupplierDocumentSubmissionConfiguration : IEntityTypeConfiguration<SupplierDocumentSubmission>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SupplierDocumentSubmission> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sp_document_submissions");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.SupplierId);
        _ = builder.Property(e => e.RequirementId);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Reference).HasMaxLength(100);
        _ = builder.Property(e => e.IssuedAt);
        _ = builder.Property(e => e.ExpiresAt);
        _ = builder.Property(e => e.Notes).HasMaxLength(2000);
        _ = builder.Property(e => e.FilePath).HasMaxLength(400);
        _ = builder.Property(e => e.OriginalName).HasMaxLength(255);
        _ = builder.Property(e => e.MimeType).HasMaxLength(100);
        _ = builder.Property(e => e.FileSize);
        _ = builder.Property(e => e.SubmittedVia).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.ReviewedAt);
        _ = builder.Property(e => e.ReviewedBy);
        _ = builder.Property(e => e.RejectionReason).HasMaxLength(2000);
        _ = builder.Property(e => e.ReviewerNotes).HasMaxLength(2000);
        _ = builder.HasIndex(e => new { e.TenantId, e.SupplierId });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}

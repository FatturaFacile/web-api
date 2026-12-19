// <copyright file="DmsDocumentConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DocumentManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="DmsDocument"/> to the dms_documents table.</summary>
public sealed class DmsDocumentConfiguration : IEntityTypeConfiguration<DmsDocument>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<DmsDocument> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("dms_documents");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.FolderId);
        _ = builder.Property(e => e.RetentionPolicyId);
        _ = builder.Property(e => e.Title).HasMaxLength(255);
        _ = builder.Property(e => e.Description);
        _ = builder.Property(e => e.DocumentType).HasMaxLength(60);
        _ = builder.Property(e => e.Status).HasMaxLength(20);
        _ = builder.Property(e => e.CurrentVersion);
        _ = builder.Property(e => e.AccessRolesJson);
        _ = builder.Property(e => e.MetadataJson);
        _ = builder.Property(e => e.SearchText);
        _ = builder.Property(e => e.RetentionUntil);
        _ = builder.Property(e => e.LegalHold);
        _ = builder.Property(e => e.LegalHoldReason).HasMaxLength(500);
        _ = builder.Property(e => e.LegalHoldAt);
        _ = builder.Property(e => e.LegalHoldBy);
        _ = builder.Property(e => e.CheckedOutBy);
        _ = builder.Property(e => e.CheckedOutAt);
        _ = builder.Property(e => e.CheckoutNote).HasMaxLength(500);
        _ = builder.Property(e => e.LockExpiresAt);
        _ = builder.Property(e => e.IsConfidential);
        _ = builder.Property(e => e.Source).HasMaxLength(30);
        _ = builder.Property(e => e.OcrText);
        _ = builder.HasOne<DmsFolder>().WithMany().HasForeignKey(e => e.FolderId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(e => e.FolderId);
        _ = builder.HasIndex(e => e.LegalHold);
        _ = builder.HasIndex(e => e.Status);
        _ = builder.HasIndex(e => e.TenantId);
    }
}

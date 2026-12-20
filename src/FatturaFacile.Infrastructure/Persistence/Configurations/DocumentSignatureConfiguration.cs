// <copyright file="DocumentSignatureConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DocumentTrust;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="DocumentSignature"/> to the document_signatures table.</summary>
public sealed class DocumentSignatureConfiguration : IEntityTypeConfiguration<DocumentSignature>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<DocumentSignature> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("document_signatures");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.DocumentType).HasMaxLength(60);
        _ = builder.Property(e => e.DocumentId);
        _ = builder.Property(e => e.Driver).HasMaxLength(20);
        _ = builder.Property(e => e.Format).HasMaxLength(30);
        _ = builder.Property(e => e.ContentSha256).HasMaxLength(64);
        _ = builder.Property(e => e.Signature);
        _ = builder.HasIndex(e => new { e.TenantId, e.DocumentId });
    }
}

// <copyright file="RmaLinkedDocumentConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.RmaEngine;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="RmaLinkedDocument"/> to the table "rma_engine_linked_documents".
/// </summary>
public sealed class RmaLinkedDocumentConfiguration : IEntityTypeConfiguration<RmaLinkedDocument>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<RmaLinkedDocument> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("rma_engine_linked_documents");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(d => d.TenantId);
        _ = builder.Property(d => d.RmaId);
        _ = builder.Property(d => d.RmaLineId);
        _ = builder.Property(d => d.DocumentType).HasMaxLength(RmaEngineDocumentTypes.MaxLength).IsRequired();
        _ = builder.Property(d => d.DocumentId);
        _ = builder.Property(d => d.Reference).HasMaxLength(RmaLinkedDocument.ReferenceMaxLength);
        _ = builder.Property(d => d.Amount).HasPrecision(18, 2);
        _ = builder.Property(d => d.Meta);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(d => d.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<RmaAuthorization>().WithMany().HasForeignKey(d => d.RmaId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(d => new { d.TenantId, d.RmaId });
    }
}

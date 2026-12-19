// <copyright file="DmsDocumentLinkConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DocumentManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="DmsDocumentLink"/> to the dms_document_links table.</summary>
public sealed class DmsDocumentLinkConfiguration : IEntityTypeConfiguration<DmsDocumentLink>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<DmsDocumentLink> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("dms_document_links");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.DocumentId);
        _ = builder.Property(e => e.LinkableType).HasMaxLength(100);
        _ = builder.Property(e => e.LinkableId);
        _ = builder.HasOne<DmsDocument>().WithMany().HasForeignKey(e => e.DocumentId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.DocumentId, e.LinkableType, e.LinkableId });
        _ = builder.HasIndex(e => new { e.LinkableType, e.LinkableId });
        _ = builder.HasIndex(e => e.TenantId);
    }
}

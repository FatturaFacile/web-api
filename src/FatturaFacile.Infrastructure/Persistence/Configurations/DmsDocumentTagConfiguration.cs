// <copyright file="DmsDocumentTagConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DocumentManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="DmsDocumentTag"/> to the dms_document_tag table.</summary>
public sealed class DmsDocumentTagConfiguration : IEntityTypeConfiguration<DmsDocumentTag>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<DmsDocumentTag> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("dms_document_tag");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.DocumentId);
        _ = builder.Property(e => e.TagId);
        _ = builder.HasOne<DmsDocument>().WithMany().HasForeignKey(e => e.DocumentId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<DmsTag>().WithMany().HasForeignKey(e => e.TagId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.DocumentId, e.TagId });
        _ = builder.HasIndex(e => e.TagId);
        _ = builder.HasIndex(e => e.TenantId);
    }
}

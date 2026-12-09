// <copyright file="RagVectorDocumentChunkConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AiOrchestrator;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="RagVectorDocumentChunk"/> to the Laravel table "rag_vector_document_chunks".
/// </summary>
public sealed class RagVectorDocumentChunkConfiguration : IEntityTypeConfiguration<RagVectorDocumentChunk>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<RagVectorDocumentChunk> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("rag_vector_document_chunks");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.SourceEntityType).HasMaxLength(RagVectorDocumentChunk.SourceTypeMaxLength).IsRequired();
        _ = builder.Property(e => e.SourceEntityId).HasMaxLength(RagVectorDocumentChunk.SourceIdMaxLength).IsRequired();
        _ = builder.Property(e => e.ChunkIndex);
        _ = builder.Property(e => e.RequiredRbacPermission).HasMaxLength(RagVectorDocumentChunk.PermissionMaxLength);
        _ = builder.Property(e => e.ChunkText).IsRequired();
        _ = builder.Property(e => e.MetadataJson);
        _ = builder.Property(e => e.EmbeddingJson);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.SourceEntityType, e.SourceEntityId, e.ChunkIndex }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}

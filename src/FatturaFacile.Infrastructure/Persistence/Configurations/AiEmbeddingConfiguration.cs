// <copyright file="AiEmbeddingConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AiCognitive;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="AiEmbedding"/> to the Laravel table "ai_embeddings".
/// </summary>
public sealed class AiEmbeddingConfiguration : IEntityTypeConfiguration<AiEmbedding>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AiEmbedding> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("ai_embeddings");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.SourceType).HasMaxLength(AiEmbedding.SourceTypeMaxLength).IsRequired();
        _ = builder.Property(e => e.SourceId).HasMaxLength(AiEmbedding.SourceIdMaxLength).IsRequired();
        _ = builder.Property(e => e.ChunkIndex);
        _ = builder.Property(e => e.Content).IsRequired();
        _ = builder.Property(e => e.ContentHash).HasMaxLength(AiEmbedding.HashLength).IsRequired();
        _ = builder.Property(e => e.EmbeddingJson).IsRequired();
        _ = builder.Property(e => e.Dimension);
        _ = builder.Property(e => e.Model).HasMaxLength(AiEmbedding.ModelMaxLength).IsRequired();
        _ = builder.Property(e => e.MetadataJson);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.SourceType, e.SourceId, e.ChunkIndex }).HasDatabaseName("aiemb_source_index");
    }
}

// <copyright file="AiEmbedding.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.AiCognitive;

/// <summary>
/// One chunk of the knowledge index of a company (table "ai_embeddings"): the text, its vector and the record it comes from.
/// </summary>
public sealed class AiEmbedding : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The longest source type.</summary>
    public const int SourceTypeMaxLength = 40;

    /// <summary>The longest source identifier.</summary>
    public const int SourceIdMaxLength = 64;

    /// <summary>The length of the content hash (a SHA-256 in hexadecimal).</summary>
    public const int HashLength = 64;

    /// <summary>The longest model name.</summary>
    public const int ModelMaxLength = 80;

    /// <summary>The model of a vector stored without one.</summary>
    public const string DefaultModel = "tenant-default";

    /// <summary>
    /// Initializes a new instance of the <see cref="AiEmbedding"/> class.
    /// </summary>
    /// <param name="sourceType">The type of the record the chunk comes from.</param>
    /// <param name="sourceId">The identifier of the record.</param>
    /// <param name="chunkIndex">The position of the chunk in the record.</param>
    /// <param name="content">The text of the chunk.</param>
    /// <param name="contentHash">The SHA-256 of the text.</param>
    /// <param name="embeddingJson">The vector, a JSON array of numbers.</param>
    /// <param name="dimension">The size of the vector.</param>
    public AiEmbedding(string sourceType, string sourceId, int chunkIndex, string content, string contentHash, string embeddingJson, int dimension)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(sourceType);
        ArgumentException.ThrowIfNullOrWhiteSpace(sourceId);
        ArgumentOutOfRangeException.ThrowIfNegative(chunkIndex);
        ArgumentException.ThrowIfNullOrWhiteSpace(content);
        ArgumentException.ThrowIfNullOrWhiteSpace(contentHash);
        ArgumentException.ThrowIfNullOrWhiteSpace(embeddingJson);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(dimension);
        SourceType = sourceType;
        SourceId = sourceId;
        ChunkIndex = chunkIndex;
        Content = content;
        ContentHash = contentHash;
        EmbeddingJson = embeddingJson;
        Dimension = dimension;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the type of the record the chunk comes from ("contact", "invoice", "quote", "fiscal_rule").</summary>
    public string SourceType { get; }

    /// <summary>Gets the identifier of the record.</summary>
    public string SourceId { get; }

    /// <summary>Gets the position of the chunk in the record.</summary>
    public int ChunkIndex { get; }

    /// <summary>Gets the text of the chunk.</summary>
    public string Content { get; private set; }

    /// <summary>Gets the SHA-256 of the text: an unchanged chunk keeps its vector.</summary>
    public string ContentHash { get; private set; }

    /// <summary>Gets the vector, a JSON array of numbers.</summary>
    public string EmbeddingJson { get; private set; }

    /// <summary>Gets the size of the vector.</summary>
    public int Dimension { get; private set; }

    /// <summary>Gets or sets the embedding model.</summary>
    public string Model { get; set; } = DefaultModel;

    /// <summary>Gets or sets the metadata of the record (its route), a JSON object.</summary>
    public string? MetadataJson { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Replaces the text and the vector of the chunk.</summary>
    /// <param name="content">The text.</param>
    /// <param name="contentHash">The SHA-256 of the text.</param>
    /// <param name="embeddingJson">The vector.</param>
    /// <param name="dimension">The size of the vector.</param>
    /// <param name="model">The embedding model.</param>
    public void Replace(string content, string contentHash, string embeddingJson, int dimension, string model)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(content);
        ArgumentException.ThrowIfNullOrWhiteSpace(contentHash);
        ArgumentException.ThrowIfNullOrWhiteSpace(embeddingJson);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(dimension);
        ArgumentException.ThrowIfNullOrWhiteSpace(model);
        Content = content;
        ContentHash = contentHash;
        EmbeddingJson = embeddingJson;
        Dimension = dimension;
        Model = model;
    }
}

// <copyright file="RagVectorDocumentChunk.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.AiOrchestrator;

/// <summary>
/// A chunk of a business record (invoice, customer, product, knowledge article) with its embedding (table
/// "rag_vector_document_chunks"). The vector is stored as a JSON array of numbers, which every supported database holds; the
/// similarity is computed by the application. A chunk may require a permission, so that the search never returns it to a user
/// who does not hold it.
/// </summary>
public sealed class RagVectorDocumentChunk : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Longest record type.</summary>
    public const int SourceTypeMaxLength = 80;

    /// <summary>Longest record identifier.</summary>
    public const int SourceIdMaxLength = 64;

    /// <summary>Longest required permission.</summary>
    public const int PermissionMaxLength = 120;

    /// <summary>
    /// Initializes a new instance of the <see cref="RagVectorDocumentChunk"/> class.
    /// </summary>
    /// <param name="sourceEntityType">The type of the record the chunk comes from.</param>
    /// <param name="sourceEntityId">The identifier of the record.</param>
    /// <param name="chunkIndex">The position of the chunk in the record.</param>
    public RagVectorDocumentChunk(string sourceEntityType, string sourceEntityId, int chunkIndex)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(sourceEntityType);
        ArgumentException.ThrowIfNullOrWhiteSpace(sourceEntityId);
        ArgumentOutOfRangeException.ThrowIfNegative(chunkIndex);
        SourceEntityType = sourceEntityType;
        SourceEntityId = sourceEntityId;
        ChunkIndex = chunkIndex;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the type of the record the chunk comes from.</summary>
    public string SourceEntityType { get; }

    /// <summary>Gets the identifier of the record.</summary>
    public string SourceEntityId { get; }

    /// <summary>Gets the position of the chunk in the record.</summary>
    public int ChunkIndex { get; }

    /// <summary>Gets or sets the permission a reader needs; <see langword="null"/> for a chunk open to every member.</summary>
    public string? RequiredRbacPermission { get; set; }

    /// <summary>Gets or sets the text of the chunk.</summary>
    public string ChunkText { get; set; } = string.Empty;

    /// <summary>Gets or sets the metadata of the record as a JSON object.</summary>
    public string? MetadataJson { get; set; }

    /// <summary>Gets or sets the embedding as a JSON array of numbers; <see langword="null"/> while it is not computed.</summary>
    public string? EmbeddingJson { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}

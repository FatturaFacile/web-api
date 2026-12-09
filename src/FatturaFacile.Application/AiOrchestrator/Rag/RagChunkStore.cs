// <copyright file="RagChunkStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Linq.Expressions;
using System.Reflection;
using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AiCognitive.Common;
using FatturaFacile.Application.AiOrchestrator.Common;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.AiOrchestrator;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.AiOrchestrator.Rag;

/// <summary>
/// Storage and similarity search of the RAG chunks (Laravel "RagVectorStore"). The company and the required permission are
/// conditions of the query itself, evaluated before the ranking and the limit, so a chunk the caller may not read is never a
/// candidate. The similarity of the newest candidates is computed here, which every supported database allows. A vector shorter than
/// the store is padded with zeros, which keeps the cosine similarity; a longer one is refused.
/// </summary>
/// <param name="chunks">The chunk repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="executor">The query executor.</param>
public sealed class RagChunkStore(IRepository<RagVectorDocumentChunk> chunks, IUnitOfWork unitOfWork, IQueryExecutor executor)
{
    /// <summary>The dimension of the stored vectors (Laravel "ai_orchestrator.rag.dimension").</summary>
    public const int Dimension = 1536;

    /// <summary>The newest chunks that are compared with the question (Laravel "ai_orchestrator.rag.candidate_limit").</summary>
    public const int CandidateLimit = 5000;

    private static readonly MethodInfo StartsWith = typeof(string).GetMethod(nameof(string.StartsWith), [typeof(string)])!;

    /// <summary>Pads a vector with zeros to the dimension of the store.</summary>
    /// <param name="vector">The vector.</param>
    /// <returns>The padded vector.</returns>
    /// <exception cref="UpstreamFailureException">The vector is empty or longer than the store holds.</exception>
    public static IReadOnlyList<double> Pad(IReadOnlyList<double> vector)
    {
        ArgumentNullException.ThrowIfNull(vector);
        EnsureFits(vector);
        return vector.Count == Dimension ? vector : [.. vector, .. new double[Dimension - vector.Count]];
    }

    /// <summary>Replaces every chunk of a record (same type and identifier of the company).</summary>
    /// <param name="type">The type of the record.</param>
    /// <param name="entityId">The identifier of the record.</param>
    /// <param name="permission">The permission a reader needs, or <see langword="null"/>.</param>
    /// <param name="replacement">The new chunks.</param>
    /// <param name="metadataJson">The metadata of the record as JSON, or <see langword="null"/>.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the chunks are saved.</returns>
    public Task ReplaceAsync(string type, string entityId, string? permission, IReadOnlyList<ChunkInput> replacement, string? metadataJson, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(replacement);
        return ReplaceCoreAsync(type, entityId, permission, replacement, metadataJson, cancellationToken);
    }

    /// <summary>Ranks the chunks the caller may read by their similarity to a question.</summary>
    /// <param name="queryVector">The vector of the question, padded.</param>
    /// <param name="access">What the caller may read.</param>
    /// <param name="entityTypes">The record types to search, or <see langword="null"/> for every type.</param>
    /// <param name="limit">The number of hits.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The hits, the most similar first.</returns>
    public Task<IReadOnlyList<RagHitDto>> SearchAsync(IReadOnlyList<double> queryVector, RagAccess access, IReadOnlyList<string>? entityTypes, int limit, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(queryVector);
        ArgumentNullException.ThrowIfNull(access);
        return SearchCoreAsync(queryVector, access, entityTypes, limit, cancellationToken);
    }

    private static Expression<Func<RagVectorDocumentChunk, bool>> Visible(RagAccess access)
    {
        var chunk = Expression.Parameter(typeof(RagVectorDocumentChunk), "c");
        var permission = Expression.Property(chunk, nameof(RagVectorDocumentChunk.RequiredRbacPermission));
        Expression body = Expression.Equal(permission, Expression.Constant(null, typeof(string)));
        if (access.Permissions.Count > 0)
        {
            var exact = access.Permissions.ToList();
            body = Expression.OrElse(body, Expression.Call(typeof(Enumerable), nameof(Enumerable.Contains), [typeof(string)], Expression.Constant(exact), permission));
        }

        foreach (var prefix in access.Prefixes)
        {
            body = Expression.OrElse(body, Expression.Call(permission, StartsWith, Expression.Constant(prefix)));
        }

        return Expression.Lambda<Func<RagVectorDocumentChunk, bool>>(body, chunk);
    }

    private static List<double>? Read(string? json)
    {
        if (string.IsNullOrEmpty(json))
        {
            return null;
        }

        try
        {
            return JsonSerializer.Deserialize<List<double>>(json);
        }
        catch (JsonException)
        {
            return null;
        }
    }

    private static JsonElement? Metadata(string? json)
    {
        if (string.IsNullOrEmpty(json))
        {
            return null;
        }

        try
        {
            using var document = JsonDocument.Parse(json);
            return document.RootElement.ValueKind == JsonValueKind.Object ? document.RootElement.Clone() : null;
        }
        catch (JsonException)
        {
            return null;
        }
    }

    private static RagHitDto ToHit(RagVectorDocumentChunk chunk, double score) => new(
        chunk.Id,
        chunk.SourceEntityType,
        chunk.SourceEntityId,
        chunk.ChunkIndex,
        chunk.ChunkText,
        Metadata(chunk.MetadataJson),
        chunk.RequiredRbacPermission,
        Math.Round(score, 6, MidpointRounding.AwayFromZero));

    private static void EnsureFits(IReadOnlyList<double> vector)
    {
        if (vector.Count == 0)
        {
            throw AiOrchestratorErrors.EmptyEmbedding();
        }

        if (vector.Count > Dimension)
        {
            throw AiOrchestratorErrors.TooLongEmbedding(vector.Count, Dimension);
        }
    }

    private async Task ReplaceCoreAsync(string type, string entityId, string? permission, IReadOnlyList<ChunkInput> replacement, string? metadataJson, CancellationToken cancellationToken)
    {
        var existing = (await chunks.ListAsync(c => c.SourceEntityType == type && c.SourceEntityId == entityId, cancellationToken).ConfigureAwait(false))
            .OrderBy(c => c.ChunkIndex)
            .ToList();
        for (var index = 0; index < replacement.Count; index++)
        {
            var chunk = existing.Find(c => c.ChunkIndex == index);
            var isNew = chunk is null;
            chunk ??= new RagVectorDocumentChunk(type, entityId, index);
            chunk.RequiredRbacPermission = permission;
            chunk.ChunkText = replacement[index].Text;
            chunk.MetadataJson = metadataJson;
            chunk.EmbeddingJson = JsonSerializer.Serialize(replacement[index].Vector);
            if (isNew)
            {
                await chunks.AddAsync(chunk, cancellationToken).ConfigureAwait(false);
            }
            else
            {
                chunks.Update(chunk);
            }
        }

        foreach (var surplus in existing.Where(c => c.ChunkIndex >= replacement.Count))
        {
            chunks.Remove(surplus);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    private async Task<IReadOnlyList<RagHitDto>> SearchCoreAsync(IReadOnlyList<double> queryVector, RagAccess access, IReadOnlyList<string>? entityTypes, int limit, CancellationToken cancellationToken)
    {
        var query = chunks.Query().Where(c => c.EmbeddingJson != null);
        if (entityTypes is { Count: > 0 })
        {
            var types = entityTypes.ToList();
            query = query.Where(c => types.Contains(c.SourceEntityType));
        }

        if (!access.Unrestricted)
        {
            query = query.Where(Visible(access));
        }

        var candidates = await executor.ToListAsync(query.OrderByDescending(c => c.UpdatedAt).Take(CandidateLimit), cancellationToken).ConfigureAwait(false);
        var hits = new List<RagHitDto>();
        foreach (var candidate in candidates)
        {
            var vector = Read(candidate.EmbeddingJson);
            if (vector is not null)
            {
                hits.Add(ToHit(candidate, VectorMath.Cosine(queryVector, vector)));
            }
        }

        return [.. hits.OrderByDescending(h => h.Score).Take(limit)];
    }
}

// <copyright file="VectorIndexService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AiCognitive.Common;
using FatturaFacile.Domain.AiCognitive;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.AiCognitive.Copilot;

/// <summary>
/// Tenant-isolated retrieval index over the ERP and the fiscal rules (Laravel "VectorIndexService"). Vectors are stored as JSON in
/// "ai_embeddings"; the ranking is a cosine similarity computed in memory over the newest candidates of the tenant, which behaves the same
/// on SQLite and PostgreSQL. The embedding is made by <see cref="IAiEmbedder"/>, which by default runs locally so no data leaves the
/// installation.
/// </summary>
/// <param name="embeddings">The stored vectors.</param>
/// <param name="source">The documents to index.</param>
/// <param name="embedder">The embedding model.</param>
/// <param name="queryExecutor">The query executor.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed partial class VectorIndexService(
    IRepository<AiEmbedding> embeddings,
    KnowledgeDocumentSource source,
    IAiEmbedder embedder,
    IQueryExecutor queryExecutor,
    IUnitOfWork unitOfWork)
{
    /// <summary>The characters of a chunk.</summary>
    public const int ChunkChars = 900;

    /// <summary>The passages a search returns when the caller gives no count.</summary>
    public const int DefaultTopK = 5;

    /// <summary>The newest vectors a search compares with the question.</summary>
    public const int MaxCandidates = 2000;

    private const int SaveBatch = 200;

    [GeneratedRegex(@"\s+", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex Whitespace { get; }

    /// <summary>Splits a text into chunks of at most <see cref="ChunkChars"/> characters after collapsing the white space.</summary>
    /// <param name="text">The text.</param>
    /// <returns>The chunks; none for a blank text.</returns>
    public static IReadOnlyList<string> Chunks(string? text)
    {
        var clean = Whitespace.Replace(text ?? string.Empty, " ").Trim();
        if (clean.Length == 0)
        {
            return [];
        }

        if (clean.Length <= ChunkChars)
        {
            return [clean];
        }

        var chunks = new List<string>();
        var start = 0;
        while (start < clean.Length)
        {
            var length = Math.Min(ChunkChars, clean.Length - start);

            // Never cut a surrogate pair in two.
            if (start + length < clean.Length && char.IsHighSurrogate(clean[start + length - 1]))
            {
                length--;
            }

            var chunk = clean.Substring(start, length).Trim();
            if (chunk.Length > 0)
            {
                chunks.Add(chunk);
            }

            start += length;
        }

        return chunks;
    }

    /// <summary>Gets the SHA-256 of a chunk, in lowercase hexadecimal.</summary>
    /// <param name="chunk">The chunk.</param>
    /// <returns>The 64 character hash.</returns>
    public static string Hash(string chunk)
    {
        ArgumentNullException.ThrowIfNull(chunk);
        return Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(chunk)));
    }

    /// <summary>Rebuilds the index of the tenant; unchanged chunks keep their vector (same hash and model).</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The counts of what was embedded, reused and removed.</returns>
    public async Task<IndexRebuildResult> RebuildAsync(CancellationToken cancellationToken)
    {
        var documents = await source.LoadAsync(cancellationToken).ConfigureAwait(false);
        var rows = await queryExecutor
            .ToListAsync(embeddings.Query().Select(e => new StoredChunk(e.Id, e.SourceType, e.SourceId, e.ChunkIndex, e.ContentHash, e.Model)), cancellationToken)
            .ConfigureAwait(false);
        var stored = new Dictionary<string, StoredChunk>(StringComparer.Ordinal);
        foreach (var row in rows)
        {
            _ = stored.TryAdd(Key(row.SourceType, row.SourceId, row.ChunkIndex), row);
        }

        var kept = new HashSet<Guid>();
        var indexed = 0;
        var reused = 0;
        var pending = 0;
        foreach (var document in documents)
        {
            var metadata = Metadata(document);
            var position = 0;
            foreach (var chunk in Chunks(document.Text))
            {
                var hash = Hash(chunk);
                if (stored.TryGetValue(Key(document.Type, document.Id, position), out var row))
                {
                    _ = kept.Add(row.Id);
                    if (string.Equals(row.ContentHash, hash, StringComparison.Ordinal) && string.Equals(row.Model, embedder.Model, StringComparison.Ordinal))
                    {
                        reused++;
                        position++;
                        continue;
                    }
                }

                await StoreAsync(row?.Id, document, position, chunk, hash, metadata, cancellationToken).ConfigureAwait(false);
                indexed++;
                position++;
                if (++pending >= SaveBatch)
                {
                    _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
                    pending = 0;
                }
            }
        }

        var removed = 0;
        foreach (var row in rows.Where(r => !kept.Contains(r.Id)))
        {
            if (await embeddings.GetByIdAsync(row.Id, cancellationToken).ConfigureAwait(false) is { } entity)
            {
                embeddings.Remove(entity);
                removed++;
            }
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new IndexRebuildResult(indexed, reused, removed);
    }

    /// <summary>Finds the passages most similar to a question.</summary>
    /// <param name="query">The question.</param>
    /// <param name="topK">The most passages to return.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The passages, the most similar first. A vector of another dimension comes from another model and is skipped.</returns>
    public Task<IReadOnlyList<KnowledgePassage>> SearchAsync(string query, int topK, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(query);
        return SearchCoreAsync(query, topK, cancellationToken);
    }

    private static string Key(string type, string id, int position) =>
        type + "|" + id + "|" + position.ToString(CultureInfo.InvariantCulture);

    private static string? Metadata(KnowledgeDocument document)
    {
        if (document.Route is null)
        {
            return null;
        }

#pragma warning disable IDE0028 // A JsonObject is not a collection expression target.
        return AiJson.Write(new JsonObject { ["route"] = document.Route });
#pragma warning restore IDE0028
    }

    private static double[]? ReadVector(string json)
    {
        try
        {
            return JsonSerializer.Deserialize<double[]>(json);
        }
        catch (JsonException)
        {
            return null;
        }
    }

    private async Task<IReadOnlyList<KnowledgePassage>> SearchCoreAsync(string query, int topK, CancellationToken cancellationToken)
    {
        var vector = await embedder.EmbedAsync(query, cancellationToken).ConfigureAwait(false);
        var candidates = await queryExecutor
            .ToListAsync(embeddings.Query().OrderByDescending(e => e.UpdatedAt).ThenBy(e => e.Id).Take(MaxCandidates), cancellationToken)
            .ConfigureAwait(false);
        var scored = new List<KnowledgePassage>();
        foreach (var candidate in candidates.Where(c => c.Dimension == vector.Count))
        {
            if (ReadVector(candidate.EmbeddingJson) is not { } stored)
            {
                continue;
            }

            var score = Math.Round(VectorMath.Cosine(vector, stored), 4, MidpointRounding.AwayFromZero);
            var route = AiNode.Text(AiJson.ToObject(candidate.MetadataJson)["route"]);
            scored.Add(new KnowledgePassage(score, candidate.SourceType, candidate.SourceId, candidate.Content, route));
        }

        var ranked = scored
            .OrderByDescending(p => p.Score)
            .ThenBy(p => p.SourceType, StringComparer.Ordinal)
            .ThenBy(p => p.SourceId, StringComparer.Ordinal)
            .Take(topK);
        return [.. ranked];
    }

    private async Task StoreAsync(Guid? existingId, KnowledgeDocument document, int position, string chunk, string hash, string? metadata, CancellationToken cancellationToken)
    {
        var vector = await embedder.EmbedAsync(chunk, cancellationToken).ConfigureAwait(false);
        var json = JsonSerializer.Serialize(vector);
        var entity = existingId is { } id ? await embeddings.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
        if (entity is null)
        {
            var created = new AiEmbedding(document.Type, document.Id, position, chunk, hash, json, vector.Count)
            {
                Model = embedder.Model,
                MetadataJson = metadata,
            };
            await embeddings.AddAsync(created, cancellationToken).ConfigureAwait(false);
            return;
        }

        entity.Replace(chunk, hash, json, vector.Count, embedder.Model);
        entity.MetadataJson = metadata;
        embeddings.Update(entity);
    }

    private sealed record StoredChunk(Guid Id, string SourceType, string SourceId, int ChunkIndex, string ContentHash, string Model);
}

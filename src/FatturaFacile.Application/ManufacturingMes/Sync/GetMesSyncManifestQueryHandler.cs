// <copyright file="GetMesSyncManifestQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Buffers.Text;
using System.Text;
using FatturaFacile.Application.ManufacturingEdge.Telemetry;
using MediatR;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.ManufacturingMes.Sync;

/// <summary>Serves a page of the revisions of the published entities.</summary>
/// <param name="authenticator">The authenticator.</param>
/// <param name="feed">The feed.</param>
/// <param name="options">The page sizes.</param>
public sealed class GetMesSyncManifestQueryHandler(MesCallerAuthenticator authenticator, MesSyncFeed feed, IOptions<MesIntegrationOptions> options)
    : IRequestHandler<GetMesSyncManifestQuery, MesSyncManifestDto>
{
    private const string CursorField = "cursor";

    /// <inheritdoc/>
    public Task<MesSyncManifestDto> Handle(GetMesSyncManifestQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static Guid Decode(string cursor)
    {
        return Base64Url.IsValid(cursor) && Guid.TryParseExact(Encoding.UTF8.GetString(Base64Url.DecodeFromChars(cursor)), "D", out var id)
            ? id
            : throw EdgeBody.Invalid(CursorField);
    }

    private async Task<MesSyncManifestDto> HandleCoreAsync(GetMesSyncManifestQuery request, CancellationToken cancellationToken)
    {
        _ = authenticator.Authenticate(request.Credentials);
        var after = string.IsNullOrEmpty(request.Cursor) ? (Guid?)null : Decode(request.Cursor);
        var (entries, watermark) = await feed.RefreshAsync(request.Resource, cancellationToken).ConfigureAwait(false);
        var limit = Math.Clamp(request.Limit ?? options.Value.ManifestPageSize, 1, options.Value.ManifestPageSize);
        var pending = entries
            .Where(e => !e.Removed && (after is not { } start || e.EntityId.CompareTo(start) > 0))
            .OrderBy(e => e.EntityId)
            .Take(limit + 1)
            .ToList();
        var items = pending.Take(limit).Select(e => new MesSyncRevisionDto(e.EntityId, e.Seq)).ToList();
        var hasMore = pending.Count > limit;
        var next = hasMore ? Base64Url.EncodeToString(Encoding.UTF8.GetBytes(items[^1].Id.ToString("D"))) : null;
        return new MesSyncManifestDto(1, request.Resource, items, next, hasMore, watermark);
    }
}

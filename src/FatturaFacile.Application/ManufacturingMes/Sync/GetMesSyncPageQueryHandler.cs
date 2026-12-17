// <copyright file="GetMesSyncPageQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using FatturaFacile.Application.Exceptions;
using MediatR;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.ManufacturingMes.Sync;

/// <summary>Serves a page of changes.</summary>
/// <param name="authenticator">The authenticator.</param>
/// <param name="feed">The feed.</param>
/// <param name="options">The page sizes.</param>
public sealed class GetMesSyncPageQueryHandler(MesCallerAuthenticator authenticator, MesSyncFeed feed, IOptions<MesIntegrationOptions> options)
    : IRequestHandler<GetMesSyncPageQuery, MesSyncPageDto>
{
    /// <inheritdoc/>
    public Task<MesSyncPageDto> Handle(GetMesSyncPageQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<MesSyncPageDto> HandleCoreAsync(GetMesSyncPageQuery request, CancellationToken cancellationToken)
    {
        _ = authenticator.Authenticate(request.Credentials);
        var (entries, watermark) = await feed.RefreshAsync(request.Resource, cancellationToken).ConfigureAwait(false);
        var after = request.AfterSeq;
        if (after is null && request.UpdatedSince is { } since)
        {
            var changed = entries.Where(e => e.ChangedAt >= since.UtcDateTime).ToList();
            after = changed.Count == 0 ? watermark : changed.Min(e => e.Seq) - 1;
        }

        if (after > watermark || after < 0)
        {
            throw new GoneException("mfg_mes_cursor_gone", "The cursor cannot be served: pull the resource again from the start.");
        }

        var limit = Math.Clamp(request.Limit ?? options.Value.DefaultPageSize, 1, options.Value.MaxPageSize);
        var pending = entries.Where(e => e.Seq > (after ?? 0)).OrderBy(e => e.Seq).Take(limit + 1).ToList();
        var page = pending.Take(limit).Select(e => new MesSyncItemDto(e.EntityId, e.Seq, e.Seq, e.Removed, JsonNode.Parse(e.Payload)!)).ToList();
        var next = page.Count == 0 ? Math.Max(after ?? 0, watermark) : page[^1].Seq;
        return new MesSyncPageDto(1, request.Resource, page, next, pending.Count > limit, watermark);
    }
}

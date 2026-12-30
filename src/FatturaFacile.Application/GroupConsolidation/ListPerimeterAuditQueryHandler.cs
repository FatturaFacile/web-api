// <copyright file="ListPerimeterAuditQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Platform.Access;
using FatturaFacile.Domain.GroupConsolidation;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Handles <see cref="ListPerimeterAuditQuery"/>.</summary>
/// <param name="events">The events.</param>
/// <param name="views">The views.</param>
/// <param name="users">The users.</param>
public sealed class ListPerimeterAuditQueryHandler(IRepository<PerimeterAuditEvent> events, PerimeterViews views, IUserDirectory users)
    : IRequestHandler<ListPerimeterAuditQuery, IReadOnlyList<PerimeterAuditDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<PerimeterAuditDto>> Handle(ListPerimeterAuditQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static JsonElement? Read(string? json)
    {
        if (json is null)
        {
            return null;
        }

        using var document = JsonDocument.Parse(json);
        return document.RootElement.Clone();
    }

    private async Task<IReadOnlyList<PerimeterAuditDto>> HandleCoreAsync(ListPerimeterAuditQuery request, CancellationToken cancellationToken)
    {
        var perimeter = await views.RequireAsync(request.PerimeterId, cancellationToken).ConfigureAwait(false);
        var rows = await events.ListAsync(e => e.PerimeterId == perimeter.Id, cancellationToken).ConfigureAwait(false);
        var names = new Dictionary<Guid, string?>();
        foreach (var userId in rows.Where(r => r.UserId is not null).Select(r => r.UserId!.Value).Distinct())
        {
            names[userId] = (await users.FindAsync(userId, cancellationToken).ConfigureAwait(false))?.Name;
        }

        return
        [
            .. rows.OrderByDescending(r => r.CreatedAt).ThenByDescending(r => r.Id).Select(r => new PerimeterAuditDto
            {
                Id = r.Id,
                Action = r.Action,
                UserId = r.UserId,
                UserName = r.UserId is { } id ? names.GetValueOrDefault(id) : null,
                Payload = Read(r.PayloadJson),
                CreatedAt = r.CreatedAt,
            }),
        ];
    }
}

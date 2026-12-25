// <copyright file="PerimeterAuditor.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.GroupConsolidation;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Writes the audit trail of the perimeters; the entry is saved with the change it describes.</summary>
/// <param name="events">The entries.</param>
/// <param name="currentUser">The caller.</param>
public sealed class PerimeterAuditor(IRepository<PerimeterAuditEvent> events, ICurrentUserService currentUser)
{
    private static readonly JsonSerializerOptions Options = new() { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };

    /// <summary>Adds an entry.</summary>
    /// <param name="perimeterId">The perimeter.</param>
    /// <param name="action">The action code.</param>
    /// <param name="payload">The details.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task RecordAsync(Guid perimeterId, string action, object payload, CancellationToken cancellationToken) =>
        events.AddAsync(
            new PerimeterAuditEvent
            {
                PerimeterId = perimeterId,
                Action = action,
                UserId = currentUser.UserId,
                PayloadJson = JsonSerializer.Serialize(payload, Options),
            },
            cancellationToken);
}

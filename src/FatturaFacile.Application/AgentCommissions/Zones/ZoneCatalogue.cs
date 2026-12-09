// <copyright file="ZoneCatalogue.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AgentCommissions.Common;
using FatturaFacile.Domain.AgentCommissions;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.AgentCommissions.Zones;

/// <summary>
/// Reads the zones of the company and keeps their code unique.
/// </summary>
/// <param name="zones">The zones.</param>
public sealed class ZoneCatalogue(IRepository<CommissionZone> zones)
{
    /// <summary>Gets a zone of the active tenant.</summary>
    /// <param name="id">The zone.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked zone.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">There is no such zone.</exception>
    public async Task<CommissionZone> RequireAsync(Guid id, CancellationToken cancellationToken) =>
        await zones.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw AgentCommissionsErrors.Zone();

    /// <summary>Lists the zones by code.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The zones.</returns>
    public async Task<IReadOnlyList<CommissionZone>> AllAsync(CancellationToken cancellationToken) =>
        [.. (await zones.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false)).OrderBy(z => z.Code, StringComparer.Ordinal).ThenBy(z => z.Id)];

    /// <summary>Requires a code that no other zone uses.</summary>
    /// <param name="code">The code.</param>
    /// <param name="except">The zone that is being changed.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the check passes.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The code is used.</exception>
    public async Task RequireFreeCodeAsync(string code, Guid? except, CancellationToken cancellationToken)
    {
        if (await zones.AnyAsync(z => z.Code == code && z.Id != except, cancellationToken).ConfigureAwait(false))
        {
            throw AgentCommissionsErrors.ZoneCode();
        }
    }
}

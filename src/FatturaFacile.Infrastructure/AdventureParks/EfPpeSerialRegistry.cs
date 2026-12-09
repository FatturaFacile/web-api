// <copyright file="EfPpeSerialRegistry.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AdventureParks.Ppe;
using FatturaFacile.Domain.AdventureParks;
using FatturaFacile.Infrastructure.Persistence;
using FatturaFacile.Infrastructure.Persistence.QueryFilters;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.Infrastructure.AdventureParks;

/// <summary>
/// Reads the serial codes of the active tenant, deleted items included (the tenant filter stays on).
/// </summary>
/// <param name="context">The context.</param>
public sealed class EfPpeSerialRegistry(ApplicationDbContext context) : IPpeSerialRegistry
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<string>> StartingWithAsync(string start, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(start);
        return ReadAsync(start, cancellationToken);
    }

    private async Task<IReadOnlyList<string>> ReadAsync(string start, CancellationToken cancellationToken) =>
        await context.Set<PpeAsset>()
            .IgnoreQueryFilters([QueryFilterNames.SoftDelete])
            .Where(a => a.SerialCode.StartsWith(start))
            .Select(a => a.SerialCode)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
}

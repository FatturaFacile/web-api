// <copyright file="NoPpeAssignmentUsageChecker.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AdventureParks.Ppe;

/// <summary>
/// Default until the tickets are ported: there are no assignments, so only the status of the item protects it.
/// </summary>
public sealed class NoPpeAssignmentUsageChecker : IPpeUsageChecker
{
    /// <inheritdoc/>
    public Task<bool> IsOutAsync(Guid ppeAssetId, CancellationToken cancellationToken) => Task.FromResult(false);
}

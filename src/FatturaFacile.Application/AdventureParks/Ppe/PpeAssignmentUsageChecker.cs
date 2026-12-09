// <copyright file="PpeAssignmentUsageChecker.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AdventureParks;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.AdventureParks.Ppe;

/// <summary>
/// An item is out while an assignment of it on a ticket has not been returned.
/// </summary>
/// <param name="assignments">The equipment handed out.</param>
public sealed class PpeAssignmentUsageChecker(IRepository<TicketPpeAssignment> assignments) : IPpeUsageChecker
{
    /// <inheritdoc/>
    public Task<bool> IsOutAsync(Guid ppeAssetId, CancellationToken cancellationToken) =>
        assignments.AnyAsync(a => a.PpeAssetId == ppeAssetId && a.ReturnedAt == null, cancellationToken);
}

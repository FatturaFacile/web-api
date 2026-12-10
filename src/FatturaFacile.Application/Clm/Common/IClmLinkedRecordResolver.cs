// <copyright file="IClmLinkedRecordResolver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Clm;

namespace FatturaFacile.Application.Clm.Common;

/// <summary>
/// Reads the records of the other modules that a contract links to (Laravel "ClmExternalModuleBridgeService"): subscriptions,
/// blanket orders, vendor bills and accruals.
/// </summary>
public interface IClmLinkedRecordResolver
{
    /// <summary>Reads a record of a module.</summary>
    /// <param name="moduleCode">The module, see <see cref="ClmLinkedModules"/>.</param>
    /// <param name="entityId">The record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>What the record holds, or null when the company has no such record.</returns>
    public Task<ClmLinkedRecordSnapshot?> ResolveAsync(string moduleCode, Guid entityId, CancellationToken cancellationToken);

    /// <summary>Passes an indexation on to the blanket orders linked to a contract.</summary>
    /// <param name="links">The links of the contract.</param>
    /// <param name="percentage">The applied percentage.</param>
    /// <param name="syncedAt">The UTC instant.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number of records that were repriced.</returns>
    public Task<int> PropagateIndexationAsync(IReadOnlyList<ClmLinkedRecord> links, decimal percentage, DateTime syncedAt, CancellationToken cancellationToken);
}

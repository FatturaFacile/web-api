// <copyright file="RecurringContractCatalogue.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.RecurringContracts;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.RecurringContracts.Contracts;

/// <summary>
/// Finds the recurring contracts of the active company.
/// </summary>
/// <param name="contracts">The contract repository.</param>
public sealed class RecurringContractCatalogue(IRepository<RecurringContract> contracts)
{
    /// <summary>Gets a contract.</summary>
    /// <param name="id">The contract.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked contract.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.EntityNotFoundException">The contract does not exist in the company.</exception>
    public async Task<RecurringContract> RequireAsync(Guid id, CancellationToken cancellationToken) =>
        await contracts.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw RecurringContractErrors.Contract();
}

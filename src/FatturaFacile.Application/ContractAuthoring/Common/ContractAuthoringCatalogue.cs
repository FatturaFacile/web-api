// <copyright file="ContractAuthoringCatalogue.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Domain.ContractAuthoring;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ContractAuthoring.Common;

/// <summary>
/// Finds the contract authoring rows of the active company.
/// </summary>
/// <param name="clauses">The clauses.</param>
/// <param name="versions">The clause versions.</param>
/// <param name="fallbacks">The clause fallbacks.</param>
/// <param name="supplierContracts">The supplier contracts.</param>
/// <param name="serviceContracts">The customer service contracts.</param>
public sealed class ContractAuthoringCatalogue(
    IRepository<ContractClause> clauses,
    IRepository<ContractClauseVersion> versions,
    IRepository<ContractClauseFallback> fallbacks,
    IRepository<SupplierContract> supplierContracts,
    IServiceContractLookup serviceContracts)
{
    /// <summary>Gets a clause.</summary>
    /// <param name="id">The clause.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked clause.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.EntityNotFoundException">The clause does not exist in the company.</exception>
    public async Task<ContractClause> RequireClauseAsync(Guid id, CancellationToken cancellationToken) =>
        await clauses.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw ContractAuthoringErrors.ClauseNotFound();

    /// <summary>Loads the versions and the fallbacks of a clause and builds its detail view.</summary>
    /// <param name="clause">The clause.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The view.</returns>
    public Task<ContractClauseDto> PresentDetailAsync(ContractClause clause, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(clause);
        return PresentDetailCoreAsync(clause, cancellationToken);
    }

    /// <summary>Checks that a contract of a kind exists in the active company.</summary>
    /// <param name="kind">The kind: customer or supplier.</param>
    /// <param name="contractId">The contract.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that ends when the contract is found.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.EntityNotFoundException">The contract does not exist.</exception>
    public async Task RequireContractAsync(string kind, Guid contractId, CancellationToken cancellationToken)
    {
        var exists = string.Equals(kind, ContractKinds.Supplier, StringComparison.Ordinal)
            ? await supplierContracts.AnyAsync(c => c.Id == contractId, cancellationToken).ConfigureAwait(false)
            : await serviceContracts.ExistsAsync(contractId, cancellationToken).ConfigureAwait(false);
        if (!exists)
        {
            throw ClmErrors.ContractNotFound();
        }
    }

    private async Task<ContractClauseDto> PresentDetailCoreAsync(ContractClause clause, CancellationToken cancellationToken)
    {
        var clauseVersions = await versions.ListAsync(v => v.ClauseId == clause.Id, cancellationToken).ConfigureAwait(false);
        var clauseFallbacks = await fallbacks.ListAsync(f => f.ClauseId == clause.Id, cancellationToken).ConfigureAwait(false);
        return ContractAuthoringPresenter.PresentClauseDetail(clause, clauseVersions, clauseFallbacks);
    }
}

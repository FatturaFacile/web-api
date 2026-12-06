// <copyright file="SupplierContractAccess.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.SupplierContracts;

/// <summary>
/// Loads the supplier contracts the handlers work on and enforces the contract policy (Laravel "SupplierContractPolicy"): a
/// contract of another tenant or company does not exist, and a locked contract cannot be changed or deleted.
/// </summary>
/// <param name="contracts">The contracts (tenant and company scoped).</param>
public sealed class SupplierContractAccess(IRepository<SupplierContract> contracts)
{
    /// <summary>
    /// Loads a contract.
    /// </summary>
    /// <param name="id">The contract.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked contract.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.EntityNotFoundException">The contract does not exist.</exception>
    public Task<SupplierContract> RequireAsync(Guid id, CancellationToken cancellationToken) => RequireCoreAsync(id, cancellationToken);

    /// <summary>
    /// Loads a contract that is not locked, for a change or a deletion.
    /// </summary>
    /// <param name="id">The contract.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked contract.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.EntityNotFoundException">The contract does not exist.</exception>
    /// <exception cref="FatturaFacile.Domain.Exceptions.ForbiddenAccessException">The contract is locked.</exception>
    public Task<SupplierContract> RequireEditableAsync(Guid id, CancellationToken cancellationToken) => RequireEditableCoreAsync(id, cancellationToken);

    private async Task<SupplierContract> RequireCoreAsync(Guid id, CancellationToken cancellationToken) =>
        await contracts.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw ProcurementErrors.ContractMissing();

    private async Task<SupplierContract> RequireEditableCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var contract = await RequireCoreAsync(id, cancellationToken).ConfigureAwait(false);
        return contract.IsLocked ? throw ProcurementErrors.ContractIsLocked() : contract;
    }
}

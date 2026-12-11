// <copyright file="ContractRegisterBook.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.ContractAuthoring.Common;
using FatturaFacile.Domain.ContractAuthoring;
using FatturaFacile.Domain.ContractRegister;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ContractRegister.Common;

/// <summary>
/// The steps the contract register actions share (Laravel "ContractRegister" and "ContractObligationService"): finding an item,
/// checking that a contract takes new items, checking an owner and labelling alerts with the contract they belong to.
/// </summary>
/// <param name="obligations">The obligations.</param>
/// <param name="supplierContracts">The supplier contracts.</param>
/// <param name="memberships">The memberships of the companies.</param>
/// <param name="catalogue">The contract authoring catalogue, which knows both kinds of contract.</param>
/// <param name="tenants">The active company.</param>
public sealed class ContractRegisterBook(
    IRepository<ContractObligation> obligations,
    IRepository<SupplierContract> supplierContracts,
    IRepository<TenantMembership> memberships,
    ContractAuthoringCatalogue catalogue,
    ITenantProvider tenants)
{
    /// <summary>Gets an obligation of the active company.</summary>
    /// <param name="id">The obligation.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked obligation.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.EntityNotFoundException">The obligation does not exist.</exception>
    public async Task<ContractObligation> RequireObligationAsync(Guid id, CancellationToken cancellationToken) =>
        await obligations.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw ContractRegisterErrors.ObligationNotFound();

    /// <summary>
    /// Checks that a contract of the company exists and still takes new items: a contract that was terminated or closed does not.
    /// </summary>
    /// <param name="kind">The kind of contract: customer or supplier.</param>
    /// <param name="contractId">The contract.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that ends when the contract is found and open.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.EntityNotFoundException">The contract does not exist.</exception>
    /// <exception cref="FatturaFacile.Domain.Exceptions.ConflictException">The contract ended.</exception>
    public async Task RequireOpenContractAsync(string kind, Guid contractId, CancellationToken cancellationToken)
    {
        await catalogue.RequireContractAsync(kind, contractId, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(kind, ContractKinds.Supplier, StringComparison.Ordinal))
        {
            return;
        }

        var ended = await supplierContracts
            .AnyAsync(c => c.Id == contractId && (c.Status == SupplierContractStatuses.Terminated || c.Status == SupplierContractStatuses.Closed), cancellationToken)
            .ConfigureAwait(false);
        if (ended)
        {
            throw ContractRegisterErrors.ContractEnded();
        }
    }

    /// <summary>
    /// Gets a contract of the register for a change. Only supplier contracts exist: a customer contract is a service contract of
    /// service management, which is not ported, so it is never found.
    /// </summary>
    /// <param name="kind">The kind of contract: customer or supplier.</param>
    /// <param name="contractId">The contract.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked supplier contract.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.EntityNotFoundException">The contract does not exist.</exception>
    public Task<SupplierContract> RequireContractAsync(string kind, Guid contractId, CancellationToken cancellationToken) =>
        string.Equals(kind, ContractKinds.Supplier, StringComparison.Ordinal)
            ? RequireSupplierContractAsync(contractId, cancellationToken)
            : throw ClmErrors.ContractNotFound();

    /// <summary>Checks that the owner of an item is an active member of the company.</summary>
    /// <param name="ownerUserId">The owner, or null.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that ends when the owner is accepted.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.FieldRuleViolationException">The owner is not a member.</exception>
    public async Task RequireMemberAsync(Guid? ownerUserId, CancellationToken cancellationToken)
    {
        if (ownerUserId is not { } owner)
        {
            return;
        }

        var tenantId = tenants.TenantId;
        var member = await memberships.AnyAsync(m => m.TenantId == tenantId && m.UserId == owner, cancellationToken).ConfigureAwait(false);
        if (!member)
        {
            throw ContractRegisterErrors.OwnerInvalid();
        }
    }

    /// <summary>Finds the number and the title of the contracts the alerts belong to; a customer contract is not known yet.</summary>
    /// <param name="alerts">The alerts.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number and the title of each supplier contract by identifier.</returns>
    public Task<IReadOnlyDictionary<Guid, (string Number, string Title)>> LabelsAsync(IReadOnlyCollection<ContractAlert> alerts, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(alerts);
        return LabelsCoreAsync(alerts, cancellationToken);
    }

    private async Task<SupplierContract> RequireSupplierContractAsync(Guid contractId, CancellationToken cancellationToken) =>
        await supplierContracts.GetByIdAsync(contractId, cancellationToken).ConfigureAwait(false) ?? throw ClmErrors.ContractNotFound();

    private async Task<IReadOnlyDictionary<Guid, (string Number, string Title)>> LabelsCoreAsync(IReadOnlyCollection<ContractAlert> alerts, CancellationToken cancellationToken)
    {
        var ids = alerts.Where(a => string.Equals(a.ContractKind, ContractKinds.Supplier, StringComparison.Ordinal)).Select(a => a.ContractId).Distinct().ToArray();
        if (ids.Length == 0)
        {
            return new Dictionary<Guid, (string Number, string Title)>();
        }

        var found = await supplierContracts.ListAsync(c => ids.Contains(c.Id), cancellationToken).ConfigureAwait(false);
        return found.ToDictionary(c => c.Id, c => (c.ContractNumber, c.Title));
    }
}

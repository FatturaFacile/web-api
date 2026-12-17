// <copyright file="ContractAccess.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.HumanResources.Contracts;

/// <summary>Loads the contracts and components that may be changed, and builds their views.</summary>
/// <param name="contracts">The contracts.</param>
/// <param name="components">The salary components.</param>
/// <param name="audit">The audit.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ContractAccess(IRepository<EmploymentContract> contracts, IRepository<ContractSalaryComponent> components, HrAudit audit, IMapper mapper)
{
    /// <summary>Finds a contract.</summary>
    /// <param name="id">The contract.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored record.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">No contract has this identifier.</exception>
    public async Task<EmploymentContract> ContractAsync(Guid id, CancellationToken cancellationToken) =>
        await contracts.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw HrErrors.ContractNotFound();

    /// <summary>Finds a component whose contract is in force.</summary>
    /// <param name="id">The component.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored record.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">No component has this identifier.</exception>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The contract is no longer in force.</exception>
    public async Task<ContractSalaryComponent> ChangeableComponentAsync(Guid id, CancellationToken cancellationToken)
    {
        var component = await components.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw HrErrors.SalaryComponentNotFound();
        var owner = component.ContractId;
        return await contracts.AnyAsync(x => x.Id == owner && x.IsActive, cancellationToken).ConfigureAwait(false) ? component : throw HrErrors.ContractNotActive();
    }

    /// <summary>Records a change in the audit ledger, without the amounts.</summary>
    /// <param name="action">The action.</param>
    /// <param name="resourceType">The type of the record.</param>
    /// <param name="resourceId">The record.</param>
    /// <param name="contractId">The contract.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task AppendAsync(string action, string resourceType, Guid resourceId, Guid contractId, CancellationToken cancellationToken) =>
        audit.AppendAsync(action, resourceType, resourceId, new Dictionary<string, object?>(StringComparer.Ordinal) { ["contract_id"] = contractId }, cancellationToken);

    /// <summary>Builds the views of contracts with their salary components.</summary>
    /// <param name="items">The contracts.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The views in the same order.</returns>
    public Task<IReadOnlyList<EmploymentContractDto>> ViewAsync(IReadOnlyList<EmploymentContract> items, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(items);
        return ViewCoreAsync(items, cancellationToken);
    }

    private async Task<IReadOnlyList<EmploymentContractDto>> ViewCoreAsync(IReadOnlyList<EmploymentContract> items, CancellationToken cancellationToken)
    {
        var ids = items.Select(x => x.Id).ToList();
        var found = await components.ListAsync(x => ids.Contains(x.ContractId), cancellationToken).ConfigureAwait(false);
        var byContract = found.OrderBy(x => x.WageTypeCode, StringComparer.Ordinal).ThenBy(x => x.ValidFrom).ToLookup(x => x.ContractId);
        return [.. items.Select(x => mapper.Map<EmploymentContractDto>(x) with { SalaryComponents = [.. byContract[x.Id].Select(mapper.Map<SalaryComponentDto>)] })];
    }
}

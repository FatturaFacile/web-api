// <copyright file="ContractSuccession.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.HumanResources.Contracts;

/// <summary>Closes the contract replaced by a new one, with its salary components.</summary>
/// <param name="contracts">The contracts.</param>
/// <param name="components">The salary components.</param>
public sealed class ContractSuccession(IRepository<EmploymentContract> contracts, IRepository<ContractSalaryComponent> components)
{
    /// <summary>Marks the previous contract as replaced; the caller saves.</summary>
    /// <param name="previous">The replaced contract.</param>
    /// <param name="next">The new contract.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task SupersedeAsync(EmploymentContract previous, EmploymentContract next, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(previous);
        ArgumentNullException.ThrowIfNull(next);
        return SupersedeCoreAsync(previous, next, cancellationToken);
    }

    private async Task SupersedeCoreAsync(EmploymentContract previous, EmploymentContract next, CancellationToken cancellationToken)
    {
        var lastDay = next.StartDate.AddDays(-1);
        previous.IsActive = false;
        previous.Status = "amended";
        previous.EndDate = previous.EndDate < next.StartDate ? previous.EndDate : lastDay;
        previous.SupersededByContractId = next.Id;
        contracts.Update(previous);
        var previousId = previous.Id;
        var start = next.StartDate;
        foreach (var component in await components.ListAsync(x => x.ContractId == previousId && (x.ValidTo == null || x.ValidTo >= start), cancellationToken).ConfigureAwait(false))
        {
            component.ValidTo = lastDay;
            components.Update(component);
        }
    }
}

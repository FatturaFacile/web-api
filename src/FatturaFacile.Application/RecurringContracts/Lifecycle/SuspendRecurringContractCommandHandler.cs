// <copyright file="SuspendRecurringContractCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Contracts;
using FatturaFacile.Domain.RecurringContracts;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.RecurringContracts.Lifecycle;

/// <summary>
/// Handles <see cref="SuspendRecurringContractCommand"/>. Like the legacy API it moves any contract to "suspended" without
/// looking at its current state.
/// </summary>
/// <param name="catalogue">The contracts.</param>
/// <param name="contracts">The contract repository.</param>
/// <param name="presenter">The contract presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SuspendRecurringContractCommandHandler(
    RecurringContractCatalogue catalogue,
    IRepository<RecurringContract> contracts,
    RecurringContractPresenter presenter,
    IUnitOfWork unitOfWork) : IRequestHandler<SuspendRecurringContractCommand, RecurringContractDto>
{
    /// <inheritdoc/>
    public Task<RecurringContractDto> Handle(SuspendRecurringContractCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<RecurringContractDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var contract = await catalogue.RequireAsync(id, cancellationToken).ConfigureAwait(false);
        contract.SetStatus(RecurringContractStatuses.Suspended);
        contracts.Update(contract);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.PresentAsync(contract, includeLogs: false, cancellationToken).ConfigureAwait(false);
    }
}

// <copyright file="CancelRecurringContractCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Contracts;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.RecurringContracts;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.RecurringContracts.Lifecycle;

/// <summary>
/// Handles <see cref="CancelRecurringContractCommand"/>. Like the legacy API it cancels a contract in any state.
/// </summary>
/// <param name="catalogue">The contracts.</param>
/// <param name="contracts">The contract repository.</param>
/// <param name="presenter">The contract presenter.</param>
/// <param name="calendar">The calendar of the active tenant.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CancelRecurringContractCommandHandler(
    RecurringContractCatalogue catalogue,
    IRepository<RecurringContract> contracts,
    RecurringContractPresenter presenter,
    ITenantCalendar calendar,
    IUnitOfWork unitOfWork) : IRequestHandler<CancelRecurringContractCommand, RecurringContractDto>
{
    /// <inheritdoc/>
    public Task<RecurringContractDto> Handle(CancelRecurringContractCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RecurringContractDto> HandleCoreAsync(CancelRecurringContractCommand command, CancellationToken cancellationToken)
    {
        var contract = await catalogue.RequireAsync(command.Id, cancellationToken).ConfigureAwait(false);
        contract.Cancel(command.CancellationReason.Value, await calendar.NowAsync(cancellationToken).ConfigureAwait(false));
        contracts.Update(contract);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.PresentAsync(contract, includeLogs: false, cancellationToken).ConfigureAwait(false);
    }
}

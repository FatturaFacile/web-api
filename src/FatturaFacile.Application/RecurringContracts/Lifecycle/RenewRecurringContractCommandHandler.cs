// <copyright file="RenewRecurringContractCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Contracts;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.RecurringContracts;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.RecurringContracts.Lifecycle;

/// <summary>
/// Handles <see cref="RenewRecurringContractCommand"/>: the new end is the current end (today for an evergreen contract) plus the
/// months, with month ends clamped.
/// </summary>
/// <param name="catalogue">The contracts.</param>
/// <param name="contracts">The contract repository.</param>
/// <param name="presenter">The contract presenter.</param>
/// <param name="calendar">The calendar of the active tenant.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RenewRecurringContractCommandHandler(
    RecurringContractCatalogue catalogue,
    IRepository<RecurringContract> contracts,
    RecurringContractPresenter presenter,
    ITenantCalendar calendar,
    IUnitOfWork unitOfWork) : IRequestHandler<RenewRecurringContractCommand, RecurringContractDto>
{
    /// <summary>The months a renewal adds when neither the request nor the contract states them.</summary>
    public const int DefaultRenewalMonths = 12;

    /// <inheritdoc/>
    public Task<RecurringContractDto> Handle(RenewRecurringContractCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RecurringContractDto> HandleCoreAsync(RenewRecurringContractCommand command, CancellationToken cancellationToken)
    {
        var contract = await catalogue.RequireAsync(command.Id, cancellationToken).ConfigureAwait(false);
        var months = command.RenewalMonths.Value ?? contract.RenewalPeriodMonths ?? DefaultRenewalMonths;
        var currentEnd = contract.EndDate ?? await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        contract.Renew(currentEnd.AddMonths(months));
        contracts.Update(contract);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.PresentAsync(contract, includeLogs: false, cancellationToken).ConfigureAwait(false);
    }
}

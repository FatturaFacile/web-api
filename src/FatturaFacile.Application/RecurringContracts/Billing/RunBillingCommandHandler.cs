// <copyright file="RunBillingCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.RecurringContracts;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.RecurringContracts.Billing;

/// <summary>
/// Handles <see cref="RunBillingCommand"/>: a manual run up to the cutoff day (today when absent).
/// </summary>
/// <param name="service">The billing service.</param>
/// <param name="presenter">The billing run presenter.</param>
/// <param name="calendar">The calendar of the active tenant.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RunBillingCommandHandler(
    RecurringBillingService service,
    BillingRunPresenter presenter,
    ITenantCalendar calendar,
    IUnitOfWork unitOfWork) : IRequestHandler<RunBillingCommand, BillingRunDto>
{
    /// <inheritdoc/>
    public Task<BillingRunDto> Handle(RunBillingCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BillingRunDto> HandleCoreAsync(RunBillingCommand command, CancellationToken cancellationToken)
    {
        var cutoff = command.CutoffDate.Value ?? await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        IReadOnlyCollection<Guid>? ids = command.ContractIds.Value is { } texts ? [.. texts.Select(text => Guid.ParseExact(text, "D"))] : null;
        var run = await service.RunAsync(cutoff, BillingRunTypes.Manual, ids, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.PresentAsync(run, cancellationToken).ConfigureAwait(false);
    }
}

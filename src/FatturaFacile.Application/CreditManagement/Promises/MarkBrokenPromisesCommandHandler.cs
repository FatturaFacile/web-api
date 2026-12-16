// <copyright file="MarkBrokenPromisesCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.CreditManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CreditManagement.Promises;

/// <summary>Handles <see cref="MarkBrokenPromisesCommand"/> (Laravel "PromiseToPayService::markBroken").</summary>
/// <param name="promises">The promises to pay.</param>
/// <param name="resolver">Closes the promises.</param>
/// <param name="calendar">The calendar of the company.</param>
public sealed class MarkBrokenPromisesCommandHandler(IRepository<CreditPromiseToPay> promises, PromiseResolver resolver, ITenantCalendar calendar)
    : IRequestHandler<MarkBrokenPromisesCommand, MarkedPromisesDto>
{
    /// <inheritdoc/>
    public Task<MarkedPromisesDto> Handle(MarkBrokenPromisesCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<MarkedPromisesDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var due = await promises.ListAsync(p => p.Status == CreditPromiseStatuses.Pending && p.PromisedOn < today, cancellationToken).ConfigureAwait(false);
        foreach (var promise in due)
        {
            _ = await resolver.ResolveAsync(promise, CreditPromiseStatuses.Broken, paidAmount: null, today, cancellationToken).ConfigureAwait(false);
        }

        return new MarkedPromisesDto { Marked = due.Count };
    }
}

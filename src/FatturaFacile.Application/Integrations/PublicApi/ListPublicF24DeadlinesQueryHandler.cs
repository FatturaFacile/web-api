// <copyright file="ListPublicF24DeadlinesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Integrations.PublicApi;

/// <summary>Handles <see cref="ListPublicF24DeadlinesQuery"/>: at most 200 forms, oldest first.</summary>
/// <param name="forms">The forms.</param>
/// <param name="calendar">The tenant calendar.</param>
/// <param name="executor">The query executor.</param>
public sealed class ListPublicF24DeadlinesQueryHandler(IRepository<F24Delegation> forms, ITenantCalendar calendar, IQueryExecutor executor)
    : IRequestHandler<ListPublicF24DeadlinesQuery, IReadOnlyList<PublicF24DeadlineDto>>
{
    private const int DefaultDaysAhead = 60;
    private const int Limit = 200;

    /// <inheritdoc/>
    public Task<IReadOnlyList<PublicF24DeadlineDto>> Handle(ListPublicF24DeadlinesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<PublicF24DeadlineDto>> HandleCoreAsync(ListPublicF24DeadlinesQuery request, CancellationToken cancellationToken)
    {
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var until = today.AddDays(request.DaysAhead ?? DefaultDaysAhead);
        var source = forms.Query().Where(f => f.Status != F24DelegationStatuses.Paid && f.Status != F24DelegationStatuses.Settled && f.PaymentDate <= until);
        if (request.IncludeOverdue == false)
        {
            source = source.Where(f => f.PaymentDate >= today);
        }

        var rows = await executor.ToListAsync(source.OrderBy(f => f.PaymentDate).ThenBy(f => f.Id).Take(Limit), cancellationToken).ConfigureAwait(false);
        return [.. rows.Select(f => new PublicF24DeadlineDto(f.Id, f.PaymentDate, f.PaymentDate < today, f.Status, f.TaxpayerName, f.TotalDebit, f.TotalCredit, f.TotalPayable))];
    }
}

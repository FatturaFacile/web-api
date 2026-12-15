// <copyright file="GetCollectionAgingQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.Collections;

/// <summary>Buckets the open amounts by the days past due.</summary>
/// <param name="collections">The collections.</param>
/// <param name="currency">The accounting currency.</param>
/// <param name="calendar">The calendar of the tenant.</param>
public sealed class GetCollectionAgingQueryHandler(IRepository<ReceivableCollection> collections, AccountingCurrency currency, ITenantCalendar calendar)
    : IRequestHandler<GetCollectionAgingQuery, CollectionAgingDto>
{
    /// <inheritdoc/>
    public Task<CollectionAgingDto> Handle(GetCollectionAgingQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.CompanyId, cancellationToken);
    }

    private async Task<CollectionAgingDto> HandleCoreAsync(Guid? companyId, CancellationToken cancellationToken)
    {
        var open = await collections.ListAsync(
            c => c.Status != ReceivableCollectionStatuses.Collected && (companyId == null || c.CompanyId == companyId || c.CompanyId == null),
            cancellationToken).ConfigureAwait(false);
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var buckets = CollectionRules.Buckets.ToDictionary(b => b, _ => 0m, StringComparer.Ordinal);
        foreach (var item in open)
        {
            var amount = item.ExpectedAmount - item.CollectedAmount;
            if (amount > 0m)
            {
                buckets[CollectionRules.BucketOf(item.DueDate, today)] += amount;
            }
        }

        var code = await currency.CodeAsync(cancellationToken).ConfigureAwait(false);
        return new CollectionAgingDto(today, companyId, code, buckets.Values.Sum(), buckets);
    }
}

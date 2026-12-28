// <copyright file="KpiContext.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Analytics;

/// <summary>What the calculators share: the date and currency of the company and the names of the contacts.</summary>
/// <param name="calendar">The calendar of the company.</param>
/// <param name="currency">The accounting currency.</param>
/// <param name="contacts">The contacts.</param>
public sealed class KpiContext(ITenantCalendar calendar, AccountingCurrency currency, IRepository<Contact> contacts)
{
    /// <summary>Gets today.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The date of the company.</returns>
    public Task<DateOnly> TodayAsync(CancellationToken cancellationToken) => calendar.TodayAsync(cancellationToken);

    /// <summary>Gets the accounting currency.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The ISO code.</returns>
    public Task<string> CurrencyAsync(CancellationToken cancellationToken) => currency.CodeAsync(cancellationToken);

    /// <summary>Gets contacts by identifier.</summary>
    /// <param name="ids">The identifiers.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The contacts found.</returns>
    public async Task<IReadOnlyDictionary<Guid, Contact>> ContactsAsync(IEnumerable<Guid> ids, CancellationToken cancellationToken)
    {
        var wanted = ids.Distinct().ToList();
        var found = await contacts.ListAsync(c => wanted.Contains(c.Id), cancellationToken).ConfigureAwait(false);
        return found.ToDictionary(c => c.Id);
    }
}

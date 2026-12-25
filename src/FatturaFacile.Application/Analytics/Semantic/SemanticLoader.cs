// <copyright file="SemanticLoader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Linq.Expressions;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Primitives;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Analytics.Semantic;

/// <summary>What the sources share: bounded reads, contacts, the accounting currency and the company scope.</summary>
/// <param name="contacts">The contacts.</param>
/// <param name="currency">The accounting currency.</param>
/// <param name="companies">The company scope.</param>
/// <param name="calendar">The calendar of the company.</param>
public sealed class SemanticLoader(
    IRepository<Contact> contacts,
    AccountingCurrency currency,
    ICompanyBranchProvider companies,
    ITenantCalendar calendar)
{
    /// <summary>The most records one table of a report reads; above it the report is refused rather than cut.</summary>
    public const int MaxSourceRows = 100_000;

    /// <summary>Reads records, refusing when there are too many to aggregate.</summary>
    /// <typeparam name="T">The entity.</typeparam>
    /// <param name="repository">The repository.</param>
    /// <param name="predicate">The filter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The records.</returns>
    public static Task<IReadOnlyList<T>> ReadAsync<T>(IRepository<T> repository, Expression<Func<T, bool>>? predicate, CancellationToken cancellationToken)
        where T : class, IEntity
    {
        ArgumentNullException.ThrowIfNull(repository);
        return BoundedAsync(repository, predicate, cancellationToken);
    }

    /// <summary>Reads contacts by identifier.</summary>
    /// <param name="ids">The identifiers.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The contacts found.</returns>
    public async Task<IReadOnlyDictionary<Guid, Contact>> ContactsAsync(IEnumerable<Guid> ids, CancellationToken cancellationToken)
    {
        var wanted = ids.Distinct().ToList();
        var found = await contacts.ListAsync(c => wanted.Contains(c.Id), cancellationToken).ConfigureAwait(false);
        return found.ToDictionary(c => c.Id);
    }

    /// <summary>Gets the accounting currency.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The ISO code.</returns>
    public Task<string> CurrencyAsync(CancellationToken cancellationToken) => currency.CodeAsync(cancellationToken);

    /// <summary>Gets today on the calendar of the company.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The date.</returns>
    public Task<DateOnly> TodayAsync(CancellationToken cancellationToken) => calendar.TodayAsync(cancellationToken);

    /// <summary>Whether a record of a company is inside the company scope; a record without company is shared.</summary>
    /// <param name="companyId">The company of the record.</param>
    /// <returns><see langword="true"/> when visible.</returns>
    public bool InScope(Guid? companyId)
    {
        return companyId is not { } id
            || (companies.ActiveCompanyId is { } active ? id == active : companies.AllowedCompanyIds?.Contains(id) != false);
    }

    private static async Task<IReadOnlyList<T>> BoundedAsync<T>(IRepository<T> repository, Expression<Func<T, bool>>? predicate, CancellationToken cancellationToken)
        where T : class, IEntity
    {
        var count = await repository.CountAsync(predicate, cancellationToken).ConfigureAwait(false);
        return count > MaxSourceRows
            ? throw AnalyticsErrors.ReportTooLarge()
            : await repository.ListAsync(predicate, cancellationToken).ConfigureAwait(false);
    }
}

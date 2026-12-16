// <copyright file="CustomerScoringSource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.CreditManagement.Common;
using FatturaFacile.Application.Sales.Receivables;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Receivables;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.CreditManagement.Scoring;

/// <summary>
/// Reads what credit scoring needs from the sales side (Laravel "ReceivablesLookupInterface"): the customer, the exposure
/// and the credit limit, with the rules the sales credit check already applies, and the issued invoices.
/// </summary>
/// <param name="contacts">The contacts.</param>
/// <param name="invoices">The invoices.</param>
/// <param name="exposure">The credit exposure calculator of the sales credit check.</param>
/// <param name="limits">The credit limits.</param>
public sealed class CustomerScoringSource(IRepository<Contact> contacts, IRepository<Invoice> invoices, CreditExposureCalculator exposure, CreditLimitCatalog limits)
{
    /// <summary>Counts the full months from a day to another; none without a first day.</summary>
    /// <param name="first">The first day.</param>
    /// <param name="today">The last day.</param>
    /// <returns>The months, never negative.</returns>
    public static int MonthsBetween(DateOnly? first, DateOnly today)
    {
        if (first is not { } start)
        {
            return 0;
        }

        var months = ((today.Year - start.Year) * 12) + today.Month - start.Month;
        if (today.Day < start.Day)
        {
            months--;
        }

        return Math.Max(0, months);
    }

    /// <summary>Fails when the customer does not exist in the company.</summary>
    /// <param name="customerId">The customer.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the customer exists.</returns>
    /// <exception cref="FieldRuleViolationException">The customer does not exist in the company.</exception>
    public async Task EnsureCustomerAsync(Guid customerId, CancellationToken cancellationToken)
    {
        if (!await contacts.AnyAsync(c => c.Id == customerId, cancellationToken).ConfigureAwait(false))
        {
            throw CreditManagementErrors.UnknownCustomer();
        }
    }

    /// <summary>Reads the display names of customers.</summary>
    /// <param name="customerIds">The customers.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The names by customer; a customer that no longer exists has none.</returns>
    public Task<IReadOnlyDictionary<Guid, string>> NamesAsync(IReadOnlyCollection<Guid> customerIds, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(customerIds);
        return ReadNamesAsync(customerIds, cancellationToken);
    }

    /// <summary>Measures a customer for the automatic factors.</summary>
    /// <param name="customerId">The customer.</param>
    /// <param name="today">The day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The figures.</returns>
    public async Task<CustomerScoringFigures> FiguresAsync(Guid customerId, DateOnly today, CancellationToken cancellationToken)
    {
        var position = await exposure.CalculateAsync(customerId, today, excludeOrderId: null, synchronize: true, cancellationToken).ConfigureAwait(false);
        var granted = await CurrentLimitAsync(customerId, today, cancellationToken).ConfigureAwait(false);
        decimal? utilisation = granted > 0m ? ReceivablesMath.Round(position.TotalExposure / granted * 100m) : null;
        var first = IssuedInvoices(customerId).OrderBy(i => i.Date).Select(i => (DateOnly?)i.Date).FirstOrDefault();
        return new CustomerScoringFigures(position.OpenInvoices, position.OverdueAmount, position.MaxDaysPastDue, utilisation, MonthsBetween(first, today));
    }

    /// <summary>Gets the gross value of the invoices issued to a customer in a period, both ends included.</summary>
    /// <param name="customerId">The customer.</param>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    /// <returns>The turnover.</returns>
    public decimal Turnover(Guid customerId, DateOnly from, DateOnly to) =>
        IssuedInvoices(customerId).Where(i => i.Date >= from && i.Date <= to).Select(i => i.TotalGross).AsEnumerable().Sum();

    /// <summary>Gets the gross value of the invoices issued to every customer in a period, both ends included.</summary>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    /// <returns>The invoiced amount.</returns>
    public decimal Invoiced(DateOnly from, DateOnly to) =>
        IssuedInvoices(customerId: null).Where(i => i.Date >= from && i.Date <= to).Select(i => i.TotalGross).AsEnumerable().Sum();

    /// <summary>Gets the credit limit in force for a customer.</summary>
    /// <param name="customerId">The customer.</param>
    /// <param name="today">The day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The granted limit; zero means no limit.</returns>
    public async Task<decimal> CurrentLimitAsync(Guid customerId, DateOnly today, CancellationToken cancellationToken) =>
        (await limits.EffectiveAsync(customerId, today, cancellationToken).ConfigureAwait(false))?.GrantedLimit ?? 0m;

    private async Task<IReadOnlyDictionary<Guid, string>> ReadNamesAsync(IReadOnlyCollection<Guid> customerIds, CancellationToken cancellationToken)
    {
        if (customerIds.Count == 0)
        {
            return new Dictionary<Guid, string>();
        }

        var ids = customerIds.Distinct().ToList();
        return (await contacts.ListAsync(c => ids.Contains(c.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id, c => c.DisplayName);
    }

    private IQueryable<Invoice> IssuedInvoices(Guid? customerId) =>
        invoices.Query()
            .Where(i => (customerId == null || i.ContactId == customerId) && (i.Status == InvoiceStatuses.Approved || i.Status == InvoiceStatuses.Posted))
            .Where(i => i.InvoiceType != InvoiceTypes.Proforma && i.InvoiceType != InvoiceTypes.CreditNote);
}

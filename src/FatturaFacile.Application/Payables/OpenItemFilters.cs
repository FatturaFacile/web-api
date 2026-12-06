// <copyright file="OpenItemFilters.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Payables;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Applies the filters of the open items list to a query (Laravel "OpenItemService::paginate").
/// </summary>
public static class OpenItemFilters
{
    /// <summary>
    /// Gets a value indicating whether the filters keep only the items that can still earn the cash discount, which needs the
    /// terms and the date and so is tested on the items rather than in the query.
    /// </summary>
    /// <param name="filter">The filters.</param>
    /// <returns><see langword="true"/> when "skonto_eligible" is on.</returns>
    public static bool SkontoEligible(OpenItemsFilter filter)
    {
        ArgumentNullException.ThrowIfNull(filter);
        return PayableInputs.Flag(filter.SkontoEligible) == true;
    }

    /// <summary>
    /// Applies the filters that the database can test.
    /// </summary>
    /// <param name="source">The query.</param>
    /// <param name="filter">The filters.</param>
    /// <returns>The filtered query.</returns>
    public static IQueryable<PayableOpenItem> Apply(IQueryable<PayableOpenItem> source, OpenItemsFilter filter)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(filter);
        var query = source;
        if (PayableInputs.Id(filter.SupplierId) is { } supplier)
        {
            query = query.Where(i => i.SupplierId == supplier);
        }

        if (PayableInputs.Text(filter.Status) is { } status)
        {
            query = query.Where(i => i.Status == status);
        }

        if (PayableInputs.Text(filter.Kind) is { } kind)
        {
            query = query.Where(i => i.Kind == kind);
        }

        if (PayableInputs.Text(filter.Currency) is { } currency)
        {
            var code = currency.ToUpperInvariant();
            query = query.Where(i => i.Currency == code);
        }

        if (PayableInputs.Day(filter.DueFrom) is { } from)
        {
            query = query.Where(i => i.DueDate >= from);
        }

        if (PayableInputs.Day(filter.DueTo) is { } to)
        {
            query = query.Where(i => i.DueDate <= to);
        }

        if (PayableInputs.Text(filter.Search) is { } search)
        {
            var term = search.ToLowerInvariant();
            query = query.Where(i => i.DocumentNumber.ToLowerInvariant().Contains(term));
        }

        return PayableInputs.Flag(filter.OnlyPayable) == true
            ? query.Where(i => i.Status == PayableItemStatuses.Open && i.OpenAmount > 0m)
            : query;
    }
}

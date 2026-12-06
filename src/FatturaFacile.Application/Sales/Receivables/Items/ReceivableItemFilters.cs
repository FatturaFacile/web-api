// <copyright file="ReceivableItemFilters.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Receivables;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Receivables.Items;

/// <summary>
/// Applies the filters of Laravel "ReceivableItemService::filtered" to the receivable items.
/// </summary>
public static class ReceivableItemFilters
{
    /// <summary>
    /// Applies every filter that is present.
    /// </summary>
    /// <param name="source">The items of the tenant.</param>
    /// <param name="filter">The validated filters.</param>
    /// <param name="today">Today in the calendar of the tenant.</param>
    /// <returns>The filtered query.</returns>
    public static IQueryable<ReceivableOpenItem> Apply(IQueryable<ReceivableOpenItem> source, ReceivablesFilter filter, DateOnly today)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(filter);
        var query = ByColumns(source, filter);
        query = ByStatus(query, ReceivablesFilterParser.Text(filter.Status), today);
        query = ByDueDate(query, filter);
        query = ByIssueDate(query, filter);
        query = ByValueDate(query, filter);
        if (ReceivablesFilterParser.Flag(filter.OpenOnly) == true)
        {
            var writtenOff = ReceivableStatus.WrittenOff.ToWire();
            query = query.Where(i => i.OpenAmount > 0m && i.Status != writtenOff);
        }

        return ByBucket(query, ReceivablesFilterParser.Text(filter.Bucket), today);
    }

    private static IQueryable<ReceivableOpenItem> ByColumns(IQueryable<ReceivableOpenItem> source, ReceivablesFilter filter)
    {
        var query = source;
        if (filter.CustomerId is { } customerId)
        {
            query = query.Where(i => i.CustomerId == customerId);
        }

        if (ReceivablesFilterParser.Text(filter.DocumentType) is { } documentType)
        {
            query = query.Where(i => i.DocumentType == documentType);
        }

        if (ReceivablesFilterParser.Text(filter.Currency) is { } currency)
        {
            query = query.Where(i => i.Currency == currency);
        }

        return query;
    }

    private static IQueryable<ReceivableOpenItem> ByStatus(IQueryable<ReceivableOpenItem> query, string? status, DateOnly today)
    {
        var open = ReceivableStatus.Open.ToWire();
        var partial = ReceivableStatus.PartiallyPaid.ToWire();
        var overdue = ReceivableStatus.Overdue.ToWire();
        return status switch
        {
            null => query,
            _ when string.Equals(status, overdue, StringComparison.Ordinal) => query.Where(i => (i.Status == open || i.Status == partial) && i.DueDate < today),
            _ when string.Equals(status, open, StringComparison.Ordinal) || string.Equals(status, partial, StringComparison.Ordinal) => query.Where(i => i.Status == status && i.DueDate >= today),
            _ => query.Where(i => i.Status == status),
        };
    }

    private static IQueryable<ReceivableOpenItem> ByDueDate(IQueryable<ReceivableOpenItem> query, ReceivablesFilter filter)
    {
        var result = query;
        if (ReceivablesFilterParser.Day(filter.DueFrom) is { } from)
        {
            result = result.Where(i => i.DueDate >= from);
        }

        if (ReceivablesFilterParser.Day(filter.DueTo) is { } to)
        {
            result = result.Where(i => i.DueDate <= to);
        }

        return result;
    }

    private static IQueryable<ReceivableOpenItem> ByIssueDate(IQueryable<ReceivableOpenItem> query, ReceivablesFilter filter)
    {
        var result = query;
        if (ReceivablesFilterParser.Day(filter.IssuedFrom) is { } from)
        {
            result = result.Where(i => i.IssueDate >= from);
        }

        if (ReceivablesFilterParser.Day(filter.IssuedTo) is { } to)
        {
            result = result.Where(i => i.IssueDate <= to);
        }

        return result;
    }

    private static IQueryable<ReceivableOpenItem> ByValueDate(IQueryable<ReceivableOpenItem> query, ReceivablesFilter filter)
    {
        var result = query;
        if (ReceivablesFilterParser.Day(filter.ValueFrom) is { } from)
        {
            result = result.Where(i => i.ValueDate >= from);
        }

        if (ReceivablesFilterParser.Day(filter.ValueTo) is { } to)
        {
            result = result.Where(i => i.ValueDate <= to);
        }

        return result;
    }

    private static IQueryable<ReceivableOpenItem> ByBucket(IQueryable<ReceivableOpenItem> query, string? key, DateOnly today)
    {
        if (key is null)
        {
            return query;
        }

        var bucket = ReceivableAgingReader.Engine().Buckets.FirstOrDefault(b => string.Equals(b.Key, key, StringComparison.Ordinal));
        if (bucket is null)
        {
            return query.Where(_ => false);
        }

        var writtenOff = ReceivableStatus.WrittenOff.ToWire();
        var open = query.Where(i => i.OpenAmount > 0m && i.Status != writtenOff);
        if (string.Equals(bucket.Key, AgingBucketEngine.Current, StringComparison.Ordinal))
        {
            return open.Where(i => i.DueDate >= today);
        }

        var newest = today.AddDays(-bucket.From);
        var bounded = open.Where(i => i.DueDate <= newest);
        if (bucket.To is not { } last)
        {
            return bounded;
        }

        var oldest = today.AddDays(-last);
        return bounded.Where(i => i.DueDate >= oldest);
    }
}

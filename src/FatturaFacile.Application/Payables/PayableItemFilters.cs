// <copyright file="PayableItemFilters.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Payables;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Applies the filters of the items list to a query (Laravel "OpenItemService::paginate"), translating the names of the web
/// client into the ones of the domain.
/// </summary>
public static class PayableItemFilters
{
    /// <summary>
    /// Gets a value indicating whether the filters keep only the items that can still earn the cash discount, which needs the
    /// terms and the date and so is tested on the items rather than in the query.
    /// </summary>
    /// <param name="filter">The filters.</param>
    /// <returns><see langword="true"/> when "skonto_only" is on.</returns>
    public static bool SkontoOnly(PayableItemsFilter filter)
    {
        ArgumentNullException.ThrowIfNull(filter);
        return PayableInputs.Flag(filter.SkontoOnly) == true;
    }

    /// <summary>
    /// Applies the filters that the database can test.
    /// </summary>
    /// <param name="source">The query.</param>
    /// <param name="filter">The filters.</param>
    /// <returns>The filtered query.</returns>
    public static IQueryable<PayableOpenItem> Apply(IQueryable<PayableOpenItem> source, PayableItemsFilter filter)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(filter);
        var query = source;
        if (PayableInputs.Id(filter.SupplierId) is { } supplier)
        {
            query = query.Where(i => i.SupplierId == supplier);
        }

        if (PayableInputs.Text(filter.Status) is { } clientStatus)
        {
            var status = PayableItemStatuses.FromClient(clientStatus);
            query = query.Where(i => i.Status == status);
        }

        query = ByDocumentType(query, PayableInputs.Text(filter.DocumentType));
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

        return PayableInputs.Flag(filter.OpenOnly) == true ? query.Where(i => i.OpenAmount > 0m) : query;
    }

    private static IQueryable<PayableOpenItem> ByDocumentType(IQueryable<PayableOpenItem> query, string? type)
    {
        const string xmlInvoice = "xml_invoice";
        const string qrBill = "qr_bill";
        const string manualBill = "manual_bill";
        return type switch
        {
            null => query,
            "credit_note" => query.Where(i => i.Kind == PayableKinds.CreditNote),
            xmlInvoice => query.Where(i => i.Kind == PayableKinds.Invoice && i.Source == PayableSources.ElectronicXml),
            qrBill => query.Where(i => i.Kind == PayableKinds.Invoice && i.Source == PayableSources.SwissQr),
            manualBill => query.Where(i => i.Kind == PayableKinds.Invoice && i.Source == PayableSources.Manual),
            _ => query,
        };
    }
}

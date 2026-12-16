// <copyright file="ListPendingInvoiceLinesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Purchases.SupplierInvoices;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AssetManagement.Assets;

/// <summary>Handles <see cref="ListPendingInvoiceLinesQuery"/> (Laravel "FixedAssetController::pendingInvoiceLines").</summary>
/// <param name="lines">The supplier invoice lines.</param>
/// <param name="invoices">The supplier invoices.</param>
/// <param name="contacts">The contacts the invoices are addressed by.</param>
/// <param name="assets">The assets.</param>
/// <param name="gridQuery">The grid executor.</param>
public sealed class ListPendingInvoiceLinesQueryHandler(
    IRepository<PassiveInvoiceLine> lines,
    IRepository<PassiveInvoice> invoices,
    IRepository<Contact> contacts,
    IRepository<ManagedAsset> assets,
    IGridQuery gridQuery) : IRequestHandler<ListPendingInvoiceLinesQuery, GridResult<PendingInvoiceLineDto>>
{
    private const string DefaultCurrency = "EUR";

    /// <inheritdoc/>
    public Task<GridResult<PendingInvoiceLineDto>> Handle(ListPendingInvoiceLinesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    [SuppressMessage("Globalization", "CA1304:Specify CultureInfo", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Globalization", "CA1311:Specify a culture or use an invariant version", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Globalization", "CA1862:Use the StringComparison method overloads to perform case-insensitive string comparisons", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Usage", "MA0011:IFormatProvider is missing", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Usage", "MA0001:StringComparison is missing", Justification = "The expression is translated to SQL by EF Core.")]
    private static IQueryable<PassiveInvoiceLine> Search(IQueryable<PassiveInvoiceLine> query, string term) =>
        query.Where(l => l.Description.ToLower().Contains(term));

    private async Task<GridResult<PendingInvoiceLineDto>> HandleCoreAsync(ListPendingInvoiceLinesQuery request, CancellationToken cancellationToken)
    {
        var linked = assets.Query().Where(a => a.PurchaseInvoiceLineId != null).Select(a => a.PurchaseInvoiceLineId!.Value);
        var source = lines.Query().Where(l => !linked.Contains(l.Id) && l.LineTotal > 0m);
        if (request.OnlyCapital)
        {
            source = source.Where(l => l.IsCapitalAsset);
        }

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            source = Search(source, request.Search.Trim().ToLowerInvariant());
        }

        var result = await gridQuery.ExecuteAsync(source.OrderByDescending(l => l.CreatedAt), PendingInvoiceLineColumns.Map, request.Grid, q => q, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<PendingInvoiceLineDto>(values);
        }

        var page = result.Page!;
        var items = await PresentAsync(page.Items, cancellationToken).ConfigureAwait(false);
        return GridResult.FromPage(new GridPagedResult<PendingInvoiceLineDto>(items, page.Total, page.CurrentPage, page.PerPage));
    }

    private async Task<IReadOnlyList<PendingInvoiceLineDto>> PresentAsync(IReadOnlyList<PassiveInvoiceLine> page, CancellationToken cancellationToken)
    {
        var invoiceIds = page.Select(l => l.PassiveInvoiceId).Distinct().ToList();
        var parents = (await invoices.ListAsync(i => invoiceIds.Contains(i.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(i => i.Id);
        var supplierIds = parents.Values.Select(i => i.SupplierId).Distinct().ToList();
        var names = (await contacts.ListAsync(c => supplierIds.Contains(c.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id, PassiveInvoiceAssembler.NameOf);
        return
        [
            .. page.Select(line =>
            {
                _ = parents.TryGetValue(line.PassiveInvoiceId, out var invoice);
                string? supplierName = null;
                if (invoice is not null)
                {
                    _ = names.TryGetValue(invoice.SupplierId, out supplierName);
                }

                return new PendingInvoiceLineDto
                {
                    Id = line.Id,
                    PassiveInvoiceId = line.PassiveInvoiceId,
                    InvoiceNumber = invoice?.InvoiceNumber,
                    InvoiceDate = invoice?.Date,
                    SupplierId = invoice?.SupplierId,
                    SupplierName = supplierName,
                    Description = line.Description,
                    LineTotal = AssetFormat.Money(line.LineTotal),
                    Currency = string.IsNullOrWhiteSpace(invoice?.Currency) ? DefaultCurrency : invoice.Currency,
                    IsCapitalAsset = line.IsCapitalAsset,
                    AssetCategoryId = line.AssetCategoryId,
                };
            }),
        ];
    }
}

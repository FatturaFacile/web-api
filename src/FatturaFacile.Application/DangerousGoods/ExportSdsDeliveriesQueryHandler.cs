// <copyright file="ExportSdsDeliveriesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Common.Export;
using FatturaFacile.Application.DebtCollection.Common;
using FatturaFacile.Application.Inventory.SafetySheets;
using FatturaFacile.Application.VatCompliance;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using MediatR;
using ITabularPdfRenderer = FatturaFacile.Application.Common.Interfaces.ITabularPdfRenderer;

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>Exports the ledger.</summary>
/// <param name="ledger">The ledger dependency.</param>
/// <param name="contacts">The contacts dependency.</param>
/// <param name="products">The products dependency.</param>
/// <param name="texts">The texts dependency.</param>
/// <param name="renderer">The renderer dependency.</param>
/// <param name="clock">The clock dependency.</param>
public sealed class ExportSdsDeliveriesQueryHandler(
    SdsLedger ledger,
    IRepository<Contact> contacts,
    IRepository<CatalogProduct> products,
    DangerousGoodsTexts texts,
    ITabularPdfRenderer renderer,
    IDateTimeProvider clock)
    : IRequestHandler<ExportSdsDeliveriesQuery, SafetySheetFile>
{
    /// <inheritdoc/>
    public Task<SafetySheetFile> Handle(ExportSdsDeliveriesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static IReadOnlyList<string> Cells(SdsDeliveryDto delivery, string? customer, string? product) =>
    [
        (delivery.SentAt ?? delivery.CreatedAt)?.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture) ?? string.Empty,
        customer ?? string.Empty,
        product ?? string.Empty,
        delivery.RevisionVersion ?? string.Empty,
        delivery.LanguageSent,
        delivery.TriggerType,
        delivery.DispatchChannel,
        delivery.RecipientPec ?? delivery.RecipientEmail ?? string.Empty,
        delivery.SdsSha256Snapshot,
        delivery.DeliveryStatus,
        delivery.ProviderMessageId ?? string.Empty,
        delivery.ErrorMessage ?? string.Empty,
    ];

    private async Task<SafetySheetFile> HandleCoreAsync(ExportSdsDeliveriesQuery request, CancellationToken cancellationToken)
    {
        var rows = (await ledger.ReadAsync(request.Filter, cancellationToken).ConfigureAwait(false)).Take(5000).ToList();
        var customerIds = rows.Select(r => r.CustomerId).Distinct().ToList();
        var productIds = rows.Select(r => r.ProductId).Distinct().ToList();
        var customers = (await contacts.ListAsync(c => customerIds.Contains(c.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id, CustomerNames.Of);
        var names = (await products.ListAsync(p => productIds.Contains(p.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(p => p.Id, p => p.Name);
        IReadOnlyList<IReadOnlyList<string>> table = [.. rows.Select(r => Cells(r, customers.GetValueOrDefault(r.CustomerId), names.GetValueOrDefault(r.ProductId)))];
        string[] columns = ["sent_at", "customer", "product", "revision", "language", "trigger", "channel", "recipient", "sha256", "status", "message_id", "error"];
        var stamp = "sds-ledger-" + clock.UtcNow.ToString("yyyyMMdd-HHmmss", CultureInfo.InvariantCulture);
        if (!string.Equals(request.Format, "pdf", StringComparison.Ordinal))
        {
            var csv = new CsvBuilder();
            csv.Row([.. columns]);
            foreach (var row in table)
            {
                csv.Row([.. row]);
            }

            return new SafetySheetFile(stamp + ".csv", "text/csv", Encoding.UTF8.GetBytes(csv.ToString()));
        }

        var language = DangerousGoodsTexts.Language(requested: null, country: null);
        var headers = new List<string>();
        foreach (var column in columns)
        {
            headers.Add(await texts.TextAsync(language, "ADR.LEDGER.COL_" + column.ToUpperInvariant(), values: null, cancellationToken).ConfigureAwait(false));
        }

        var title = await texts.TextAsync(language, "ADR.LEDGER.TITLE", values: null, cancellationToken).ConfigureAwait(false);
        var pdf = await renderer.RenderAsync(new TabularPdfDocument(title, stamp, headers, table, []), firstPage: 1, cancellationToken).ConfigureAwait(false);
        return new SafetySheetFile(stamp + ".pdf", "application/pdf", pdf);
    }
}

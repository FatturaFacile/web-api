// <copyright file="ExportPagoPaDebtPositionsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Common.Export;
using FatturaFacile.Domain.PagoPaEbillHub;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PagoPa;

/// <summary>Handles <see cref="ExportPagoPaDebtPositionsQuery"/>: one row per debt position, oldest first.</summary>
/// <param name="positions">The debt positions.</param>
/// <param name="clock">The clock.</param>
public sealed class ExportPagoPaDebtPositionsQueryHandler(IRepository<PagoPaDebtPosition> positions, IDateTimeProvider clock)
    : IRequestHandler<ExportPagoPaDebtPositionsQuery, PagoPaExportFile>
{
    private const string ContentType = "text/csv; charset=utf-8";

    private static readonly object?[] Header =
    [
        "id", "config_id", "invoice_id", "iuv", "notice_number", "debtor_fiscal_code", "debtor_full_name", "amount_cents",
        "paid_amount_cents", "currency", "due_date", "validity_date", "gpd_sync_status", "payment_status", "causale", "created_at",
    ];

    /// <inheritdoc/>
    public Task<PagoPaExportFile> Handle(ExportPagoPaDebtPositionsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private static object?[] Row(PagoPaDebtPosition p) =>
    [
        p.Id,
        p.ConfigId,
        p.InvoiceId,
        p.Iuv,
        p.NoticeNumber,
        p.DebtorFiscalCode,
        p.DebtorFullName,
        p.AmountCents,
        p.PaidAmountCents,
        p.Currency,
        p.DueDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
        p.ValidityDate?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
        p.GpdSyncStatus,
        p.PaymentStatus,
        p.Causale,
        p.CreatedAt,
    ];

    private async Task<PagoPaExportFile> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var rows = await positions.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        var csv = new CsvBuilder();
        csv.Row(Header);
        foreach (var row in rows.OrderBy(p => p.CreatedAt).ThenBy(p => p.Id))
        {
            csv.Row(Row(row));
        }

        var name = string.Create(CultureInfo.InvariantCulture, $"pagopa-debt-positions-{clock.UtcNow:yyyyMMdd}.csv");
        return new PagoPaExportFile(name, ContentType, Encoding.UTF8.GetBytes(csv.ToString()).AsMemory());
    }
}

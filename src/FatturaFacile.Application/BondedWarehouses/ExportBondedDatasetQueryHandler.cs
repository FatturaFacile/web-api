// <copyright file="ExportBondedDatasetQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Common.Export;
using FatturaFacile.Application.Common.Interfaces;
using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Application.VatCompliance;
using MediatR;

namespace FatturaFacile.Application.BondedWarehouses;

/// <summary>
/// Handles <see cref="ExportBondedDatasetQuery"/>. The column titles are the stable column keys.
/// </summary>
/// <param name="sender">Runs the list queries, so that the export matches the lists.</param>
/// <param name="renderer">The PDF renderer.</param>
/// <param name="clock">The clock.</param>
public sealed class ExportBondedDatasetQueryHandler(ISender sender, ITabularPdfRenderer renderer, IDateTimeProvider clock)
    : IRequestHandler<ExportBondedDatasetQuery, LedgerExportFile>
{
    /// <inheritdoc/>
    public Task<LedgerExportFile> Handle(ExportBondedDatasetQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string Number(decimal value, string format) => value.ToString(format, CultureInfo.InvariantCulture);

    private static string Day(DateOnly? value) => value?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) ?? string.Empty;

    /// <summary>A cell never starts a formula in a spreadsheet; signed numbers stay numbers.</summary>
    /// <param name="cell">The cell.</param>
    /// <returns>The safe cell.</returns>
    private static string Safe(string cell) =>
        cell.Length > 0 && cell[0] is '=' or '+' or '-' or '@' && !decimal.TryParse(cell, NumberStyles.Number, CultureInfo.InvariantCulture, out _)
            ? "'" + cell
            : cell;

    private async Task<LedgerExportFile> HandleCoreAsync(ExportBondedDatasetQuery request, CancellationToken cancellationToken)
    {
        var (columns, rows) = await TableAsync(request, cancellationToken).ConfigureAwait(false);
        var name = "bonded-warehouses-" + request.Dataset + "-" + clock.UtcNow.ToString("yyyyMMdd", CultureInfo.InvariantCulture);
        if (string.Equals(request.Format, "pdf", StringComparison.Ordinal))
        {
            var document = new TabularPdfDocument(request.Dataset, string.Empty, columns, rows, []);
            var bytes = await renderer.RenderAsync(document, 1, cancellationToken).ConfigureAwait(false);
            return new LedgerExportFile(bytes, "application/pdf", name + ".pdf");
        }

        var csv = new CsvBuilder();
        csv.Row([.. columns]);
        foreach (var row in rows)
        {
            csv.Row([.. row.Select(Safe)]);
        }

        byte[] content = [.. Encoding.UTF8.GetPreamble(), .. Encoding.UTF8.GetBytes(csv.ToString())];
        return new LedgerExportFile(content, "text/csv; charset=utf-8", name + ".csv");
    }

    private async Task<(IReadOnlyList<string> Columns, IReadOnlyList<IReadOnlyList<string>> Rows)> TableAsync(
        ExportBondedDatasetQuery request,
        CancellationToken cancellationToken)
    {
        switch (request.Dataset)
        {
            case "mrn-lots":
                var lots = await sender.Send(request.Lots, cancellationToken).ConfigureAwait(false);
                return (
                    ["mrn_number", "mrn_item_number", "declaration_type", "entry_date", "taric_hs_code", "country_of_origin", "initial_quantity", "remaining_quantity", "remaining_net_weight_kg", "customs_statistical_value", "suspended_duty_amount", "suspended_vat_amount", "cgu_engaged_amount", "customs_status"],
                    lots.Items.Select(IReadOnlyList<string> (l) =>
                    [
                        l.MrnNumber, l.MrnItemNumber.ToString(CultureInfo.InvariantCulture), l.DeclarationType, Day(l.EntryDate), l.TaricHsCode, l.CountryOfOrigin,
                        Number(l.InitialQuantity, "0.0000"), Number(l.RemainingQuantity, "0.0000"), Number(l.RemainingNetWeightKg, "0.000"),
                        Number(l.CustomsStatisticalValue, "0.00"), Number(l.SuspendedDutyAmount, "0.00"), Number(l.SuspendedVatAmount, "0.00"),
                        Number(l.CguEngagedAmount, "0.00"), l.CustomsStatus,
                    ]).ToList());
            case "cgu-ledger":
                var ledger = await sender.Send(request.Ledger, cancellationToken).ConfigureAwait(false);
                return (
                    ["recorded_at", "reference_type", "movement_direction", "duty_amount", "vat_amount", "total_cgu_delta", "running_utilized_balance", "remaining_plafond"],
                    ledger.Items.Select(IReadOnlyList<string> (e) =>
                    [
                        e.RecordedAt.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture), e.ReferenceType, e.MovementDirection,
                        Number(e.DutyAmount, "0.00"), Number(e.VatAmount, "0.00"), Number(e.TotalCguDelta, "0.00"),
                        Number(e.RunningUtilizedBalance, "0.00"), Number(e.RemainingPlafond, "0.00"),
                    ]).ToList());
            case "vat-register":
                var register = await sender.Send(request.Register, cancellationToken).ConfigureAwait(false);
                return (
                    ["register_progressive_number", "movement_date", "movement_type", "lot_reference", "quantity", "base_goods_value", "storage_and_processing_services_value", "total_taxable_extraction_base", "vat_rate_percent", "vat_amount", "sdi_document_type", "f24_payment_reference", "f24_payment_date"],
                    register.Items.Select(IReadOnlyList<string> (r) =>
                    [
                        r.RegisterProgressiveNumber.ToString(CultureInfo.InvariantCulture), Day(r.MovementDate), r.MovementType, r.LotReference ?? string.Empty,
                        Number(r.Quantity, "0.0000"), Number(r.BaseGoodsValue, "0.00"), Number(r.StorageAndProcessingServicesValue, "0.00"),
                        Number(r.TotalTaxableExtractionBase, "0.00"), Number(r.VatRatePercent, "0.0000"), Number(r.VatAmount, "0.00"),
                        r.SdiDocumentType, r.F24PaymentReference ?? string.Empty, Day(r.F24PaymentDate),
                    ]).ToList());
            default:
                var audits = await sender.Send(request.Audits, cancellationToken).ConfigureAwait(false);
                return (
                    ["audit_date", "audit_type", "wms_physical_quantity", "customs_ledger_quantity", "discrepancy_quantity", "discrepancy_status", "partner_or_carrier_name", "partner_aeo_status", "security_seal_verified", "findings"],
                    audits.Items.Select(IReadOnlyList<string> (a) =>
                    [
                        Day(a.AuditDate), a.AuditType, Number(a.WmsPhysicalQuantity, "0.0000"), Number(a.CustomsLedgerQuantity, "0.0000"),
                        Number(a.DiscrepancyQuantity, "0.0000"), a.DiscrepancyStatus, a.PartnerOrCarrierName ?? string.Empty,
                        a.PartnerAeoStatus ?? string.Empty, a.SecuritySealVerified ? "1" : "0", a.Findings ?? string.Empty,
                    ]).ToList());
        }
    }
}

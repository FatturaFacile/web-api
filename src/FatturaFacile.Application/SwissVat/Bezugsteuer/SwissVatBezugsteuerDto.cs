// <copyright file="SwissVatBezugsteuerDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Ledger;
using FatturaFacile.Application.Ledger.TaxSettlements;
using FatturaFacile.Domain.SwissVat;

namespace FatturaFacile.Application.SwissVat.Bezugsteuer;

/// <summary>
/// A reverse-charge entry as the API shows it (Laravel "BezugsteuerEntryResource"): the amounts are decimal strings.
/// </summary>
/// <param name="Id">The entry.</param>
/// <param name="SwissVatReturnId">The return the entry is reported in.</param>
/// <param name="SourceDocumentType">The type of the document the entry was detected on.</param>
/// <param name="SourceDocumentId">The document the entry was detected on.</param>
/// <param name="SupplierId">The supplier contact.</param>
/// <param name="SupplierName">The supplier name.</param>
/// <param name="SupplierCountry">The supplier country.</param>
/// <param name="SupplierVatNumber">The VAT number of the supplier.</param>
/// <param name="InvoiceNumber">The number of the invoice.</param>
/// <param name="InvoiceDate">The date of the invoice (yyyy-MM-dd).</param>
/// <param name="ServiceCategory">The service category.</param>
/// <param name="Description">The description of the service.</param>
/// <param name="Currency">The currency of the invoice.</param>
/// <param name="OriginalNetAmount">The net amount in the invoice currency.</param>
/// <param name="ExchangeRate">The exchange rate to Swiss francs, with six decimals.</param>
/// <param name="NetAmountChf">The net amount in Swiss francs.</param>
/// <param name="VatRatePercent">The reverse-charge rate.</param>
/// <param name="TaxAmountChf">The reverse-charge tax.</param>
/// <param name="DeductibleInputTaxChf">The deductible input tax.</param>
/// <param name="AfcBox">The box of the form.</param>
/// <param name="DetectionSource">How the entry was found.</param>
/// <param name="DetectionReason">Why the entry was found.</param>
/// <param name="Status">The status.</param>
/// <param name="ConfirmedAt">The instant the entry was confirmed (ISO 8601).</param>
public sealed record SwissVatBezugsteuerDto(
    Guid Id,
    Guid? SwissVatReturnId,
    string? SourceDocumentType,
    Guid? SourceDocumentId,
    Guid? SupplierId,
    string SupplierName,
    string SupplierCountry,
    string? SupplierVatNumber,
    string? InvoiceNumber,
    string InvoiceDate,
    string ServiceCategory,
    string Description,
    string Currency,
    string OriginalNetAmount,
    string ExchangeRate,
    string NetAmountChf,
    string VatRatePercent,
    string TaxAmountChf,
    string DeductibleInputTaxChf,
    string AfcBox,
    string DetectionSource,
    string? DetectionReason,
    string Status,
    string? ConfirmedAt)
{
    /// <summary>
    /// Builds the DTO of an entry.
    /// </summary>
    /// <param name="entry">The entry.</param>
    /// <returns>The DTO.</returns>
    public static SwissVatBezugsteuerDto From(SwissVatBezugsteuerEntry entry)
    {
        ArgumentNullException.ThrowIfNull(entry);
        return new SwissVatBezugsteuerDto(
            entry.Id,
            entry.SwissVatReturnId,
            entry.SourceDocumentType,
            entry.SourceDocumentId,
            entry.SupplierId,
            entry.SupplierName,
            entry.SupplierCountry,
            entry.SupplierVatNumber,
            entry.InvoiceNumber,
            LedgerDateFormat.Day(entry.InvoiceDate),
            entry.ServiceCategory,
            entry.Description,
            entry.Currency,
            VatSettlementDto.Two(entry.OriginalNetAmount),
            entry.ExchangeRate.ToString("0.000000", CultureInfo.InvariantCulture),
            VatSettlementDto.Two(entry.NetAmountChf),
            VatSettlementDto.Two(entry.VatRatePercent),
            VatSettlementDto.Two(entry.TaxAmountChf),
            VatSettlementDto.Two(entry.DeductibleInputTaxChf),
            entry.AfcBox,
            entry.DetectionSource,
            entry.DetectionReason,
            entry.Status,
            LedgerDateFormat.Instant(entry.ConfirmedAt));
    }
}

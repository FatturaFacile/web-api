// <copyright file="ZReportTotals.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>The totals of a Z closure.</summary>
/// <param name="ZReportNumber">The closure number.</param>
/// <param name="ReceiptsCount">The sale receipts.</param>
/// <param name="VoidsCount">The voids.</param>
/// <param name="ReturnsCount">The returns.</param>
/// <param name="TotalCash">The net cash takings.</param>
/// <param name="TotalElectronic">The net electronic takings.</param>
/// <param name="TotalAmount">The net total.</param>
/// <param name="VatBreakdown">The VAT summary.</param>
/// <param name="TransmissionId">The identifier of the tax authority, when the device already sent the day.</param>
public sealed record ZReportTotals(
    int ZReportNumber,
    int ReceiptsCount,
    int VoidsCount,
    int ReturnsCount,
    decimal TotalCash,
    decimal TotalElectronic,
    decimal TotalAmount,
    IReadOnlyList<VatBreakdownRow> VatBreakdown,
    string? TransmissionId = null);

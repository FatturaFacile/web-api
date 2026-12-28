// <copyright file="FiscalReceiptPreviewDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>A receipt as it would be, nothing recorded or sent.</summary>
public sealed record FiscalReceiptPreviewDto
{
    /// <summary>Gets the kind.</summary>
    public string DocumentType { get; init; } = string.Empty;

    /// <summary>Gets the total.</summary>
    public decimal TotalAmount { get; init; }

    /// <summary>Gets the cash.</summary>
    public decimal CashAmount { get; init; }

    /// <summary>Gets the electronic payment.</summary>
    public decimal ElectronicAmount { get; init; }

    /// <summary>Gets the cash rounding.</summary>
    public decimal CashRoundingDelta { get; init; }

    /// <summary>Gets the rounding step of Swiss devices.</summary>
    public decimal? CashRoundingStep { get; init; }

    /// <summary>Gets the VAT totals.</summary>
    public IReadOnlyList<VatBreakdownRow> VatBreakdown { get; init; } = [];

    /// <summary>Gets the device payload.</summary>
    public string Payload { get; init; } = string.Empty;

    /// <summary>Gets the payload format.</summary>
    public string PayloadFormat { get; init; } = string.Empty;

    /// <summary>Gets the UID-MWST.</summary>
    public string? UidMwst { get; init; }

    /// <summary>Gets the lottery barcode.</summary>
    public FiscalBarcodeDto? LotteryBarcode { get; init; }
}

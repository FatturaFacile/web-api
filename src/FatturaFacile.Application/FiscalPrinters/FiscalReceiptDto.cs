// <copyright file="FiscalReceiptDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>A fiscal document.</summary>
public sealed record FiscalReceiptDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the till order.</summary>
    public Guid? PosOrderId { get; init; }

    /// <summary>Gets the device identifier.</summary>
    public Guid FiscalDeviceId { get; init; }

    /// <summary>Gets the device.</summary>
    public FiscalReceiptDeviceDto? Device { get; init; }

    /// <summary>Gets the kind.</summary>
    public string DocumentType { get; init; } = string.Empty;

    /// <summary>Gets the Z closure.</summary>
    public int? ZClosureNumber { get; init; }

    /// <summary>Gets the number within the day.</summary>
    public int? ReceiptProgressiveNumber { get; init; }

    /// <summary>Gets the lottery code.</summary>
    public string? LotteryCode { get; init; }

    /// <summary>Gets the customer tax code.</summary>
    public string? CustomerTaxIdForInvoice { get; init; }

    /// <summary>Gets the reversed document.</summary>
    public Guid? OriginalEmissionId { get; init; }

    /// <summary>Gets the RT serial of the reversed document.</summary>
    public string? OriginalMatricolaRt { get; init; }

    /// <summary>Gets the date of the reversed document.</summary>
    public DateOnly? OriginalEmissionDate { get; init; }

    /// <summary>Gets the Z closure of the reversed document.</summary>
    public int? OriginalZClosureNumber { get; init; }

    /// <summary>Gets the number of the reversed document.</summary>
    public int? OriginalReceiptNumber { get; init; }

    /// <summary>Gets the cash.</summary>
    public decimal CashAmount { get; init; }

    /// <summary>Gets the electronic payment.</summary>
    public decimal ElectronicAmount { get; init; }

    /// <summary>Gets the cash rounding.</summary>
    public decimal CashRoundingDelta { get; init; }

    /// <summary>Gets the total.</summary>
    public decimal TotalAmount { get; init; }

    /// <summary>Gets the VAT totals.</summary>
    public IReadOnlyList<VatBreakdownRow> VatBreakdown { get; init; } = [];

    /// <summary>Gets the state.</summary>
    public string TransmissionStatus { get; init; } = string.Empty;

    /// <summary>Gets when the device printed.</summary>
    public DateTime? EmittedAt { get; init; }

    /// <summary>Gets a value indicating whether a sale was voided.</summary>
    public bool Voided { get; init; }

    /// <summary>Gets the reason of a reversal.</summary>
    public string? VoidReason { get; init; }

    /// <summary>Gets the lines, in the detail only.</summary>
    public IReadOnlyList<ReceiptLine>? Lines { get; init; }

    /// <summary>Gets the payload, in the detail or while pending.</summary>
    public string? RawRequestPayload { get; init; }

    /// <summary>Gets the answer of the device, in the detail only.</summary>
    public string? RawDeviceResponse { get; init; }

    /// <summary>Gets the creation instant.</summary>
    public DateTime? CreatedAt { get; init; }
}

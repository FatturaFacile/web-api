// <copyright file="FiscalClosureDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>A daily Z closure; the XML report is downloaded from its own route.</summary>
public sealed record FiscalClosureDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the device.</summary>
    public Guid FiscalDeviceId { get; init; }

    /// <summary>Gets the device summary.</summary>
    public FiscalClosureDeviceDto? Device { get; init; }

    /// <summary>Gets the closed day.</summary>
    public DateOnly ClosureDate { get; init; }

    /// <summary>Gets the Z report number.</summary>
    public int ZReportNumber { get; init; }

    /// <summary>Gets the number of sale receipts.</summary>
    public int ReceiptsCount { get; init; }

    /// <summary>Gets the number of voids.</summary>
    public int VoidsCount { get; init; }

    /// <summary>Gets the number of returns.</summary>
    public int ReturnsCount { get; init; }

    /// <summary>Gets the cash total.</summary>
    public decimal TotalCash { get; init; }

    /// <summary>Gets the electronic total.</summary>
    public decimal TotalElectronicPayment { get; init; }

    /// <summary>Gets the total.</summary>
    public decimal TotalAmount { get; init; }

    /// <summary>Gets the VAT summary.</summary>
    public IReadOnlyList<VatBreakdownRow> TotalVatBreakdown { get; init; } = [];

    /// <summary>Gets the transmission identifier of the tax authority.</summary>
    public string? AdeTransmissionId { get; init; }

    /// <summary>Gets the transmission state.</summary>
    public string TransmissionStatus { get; init; } = string.Empty;

    /// <summary>Gets why the transmission was refused.</summary>
    public string? RejectionReason { get; init; }

    /// <summary>Gets the corrispettivi register entry.</summary>
    public Guid? CorrispettiviRegisterEntryId { get; init; }

    /// <summary>Gets the journal entry.</summary>
    public Guid? JournalEntryId { get; init; }

    /// <summary>Gets the user who closed the day.</summary>
    public Guid? ClosedByUserId { get; init; }

    /// <summary>Gets when the day was closed.</summary>
    public DateTime? ClosedAt { get; init; }
}

// <copyright file="AssetDisposalDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AssetManagement.Lifecycle;

/// <summary>The disposal of an asset or of a share of it (Laravel "AssetDisposalResource").</summary>
public sealed record AssetDisposalDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the asset.</summary>
    public Guid AssetId { get; init; }

    /// <summary>Gets the disposal number.</summary>
    public string DisposalNumber { get; init; } = string.Empty;

    /// <summary>Gets the type.</summary>
    public string DisposalType { get; init; } = string.Empty;

    /// <summary>Gets the date of the disposal.</summary>
    public DateOnly DisposalDate { get; init; }

    /// <summary>Gets the percentage disposed of.</summary>
    public string? DisposedPercentage { get; init; }

    /// <summary>Gets a value indicating whether only a share was disposed of.</summary>
    public bool IsPartial { get; init; }

    /// <summary>Gets the gross cost derecognised.</summary>
    public string? AssetCostAtDisposal { get; init; }

    /// <summary>Gets the accumulated depreciation derecognised.</summary>
    public string? AccumulatedDepreciationAtDisposal { get; init; }

    /// <summary>Gets the carrying amount derecognised.</summary>
    public string? CarryingAmountAtDisposal { get; init; }

    /// <summary>Gets the proceeds.</summary>
    public string? ProceedsAmount { get; init; }

    /// <summary>Gets the costs of the disposal.</summary>
    public string? DisposalCosts { get; init; }

    /// <summary>Gets the statutory gain or loss.</summary>
    public string? GainLossAmount { get; init; }

    /// <summary>Gets the carrying amount of the tax book derecognised.</summary>
    public string? FiscalCarryingAmountAtDisposal { get; init; }

    /// <summary>Gets the tax gain or loss.</summary>
    public string? FiscalGainLossAmount { get; init; }

    /// <summary>Gets the years the taxable gain is spread over.</summary>
    public int? FiscalGainSpreadYears { get; init; }

    /// <summary>Gets the buyer.</summary>
    public Guid? BuyerContactId { get; init; }

    /// <summary>Gets the sales invoice.</summary>
    public Guid? SalesInvoiceId { get; init; }

    /// <summary>Gets the number of the disposal document.</summary>
    public string? DisposalDocumentNumber { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the journal entry the disposal was posted to.</summary>
    public Guid? JournalEntryId { get; init; }

    /// <summary>Gets a value indicating whether an approval workflow locks the disposal.</summary>
    public bool IsLocked { get; init; }

    /// <summary>Gets the reason.</summary>
    public string? Reason { get; init; }

    /// <summary>Gets when the disposal was completed.</summary>
    public DateTime? CompletedAt { get; init; }
}

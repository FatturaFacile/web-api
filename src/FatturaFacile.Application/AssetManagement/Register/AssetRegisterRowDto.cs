// <copyright file="AssetRegisterRowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AssetManagement.Register;

/// <summary>One asset of the register.</summary>
public sealed record AssetRegisterRowDto : AssetRegisterTotalsDto
{
    /// <summary>Gets the asset.</summary>
    public Guid AssetId { get; init; }

    /// <summary>Gets the asset number.</summary>
    public string AssetNumber { get; init; } = string.Empty;

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the category code.</summary>
    public string CategoryCode { get; init; } = string.Empty;

    /// <summary>Gets the category name.</summary>
    public string CategoryName { get; init; } = string.Empty;

    /// <summary>Gets the acquisition date.</summary>
    public DateOnly? AcquisitionDate { get; init; }

    /// <summary>Gets the capitalization date.</summary>
    public DateOnly? CapitalizationDate { get; init; }

    /// <summary>Gets the date the asset went in service.</summary>
    public DateOnly? InServiceDate { get; init; }

    /// <summary>Gets the disposal date.</summary>
    public DateOnly? DisposalDate { get; init; }

    /// <summary>Gets the supplier.</summary>
    public string SupplierName { get; init; } = string.Empty;

    /// <summary>Gets the purchase invoice.</summary>
    public string PurchaseInvoiceNumber { get; init; } = string.Empty;

    /// <summary>Gets the depreciation method of the book.</summary>
    public string DepreciationMethod { get; init; } = string.Empty;

    /// <summary>Gets the fiscal regime.</summary>
    public string FiscalRegime { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether the half rate of the first year applied.</summary>
    public bool FirstYearHalfApplied { get; init; }

    /// <summary>Gets the annual rate in percent.</summary>
    public string RatePercent { get; init; } = "0.0000";

    /// <summary>Gets the net book value at the start of the year.</summary>
    public string OpeningNetBookValue { get; init; } = "0.00";

    /// <summary>Gets the incentive regime.</summary>
    public string IncentiveRegime { get; init; } = "none";

    /// <summary>Gets the tax credit instalment of the year.</summary>
    public string IncentiveTaxCreditYear { get; init; } = "0.00";
}

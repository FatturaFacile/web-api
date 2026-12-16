// <copyright file="ParallelRowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AssetManagement.Depreciation;

/// <summary>One period of the parallel comparison of the statutory and the tax book (decimal strings).</summary>
public sealed record ParallelRowDto
{
    /// <summary>Gets the period code.</summary>
    public string PeriodCode { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether the statutory charge is already calculated.</summary>
    public bool IsPostedCivil { get; init; }

    /// <summary>Gets a value indicating whether the tax charge is already calculated.</summary>
    public bool IsPostedFiscal { get; init; }

    /// <summary>Gets the statutory book value at the start of the period.</summary>
    public string CivilOpening { get; init; } = string.Empty;

    /// <summary>Gets the statutory charge.</summary>
    public string CivilDepreciation { get; init; } = string.Empty;

    /// <summary>Gets the statutory accumulated depreciation.</summary>
    public string CivilAccumulated { get; init; } = string.Empty;

    /// <summary>Gets the statutory book value at the end of the period.</summary>
    public string CivilClosing { get; init; } = string.Empty;

    /// <summary>Gets the tax book value at the start of the period.</summary>
    public string FiscalOpening { get; init; } = string.Empty;

    /// <summary>Gets the tax charge.</summary>
    public string FiscalDepreciation { get; init; } = string.Empty;

    /// <summary>Gets the tax accumulated depreciation.</summary>
    public string FiscalAccumulated { get; init; } = string.Empty;

    /// <summary>Gets the tax book value at the end of the period.</summary>
    public string FiscalClosing { get; init; } = string.Empty;

    /// <summary>Gets the tax charge less the statutory charge.</summary>
    public string TemporaryDifference { get; init; } = string.Empty;

    /// <summary>Gets the statutory book value less the tax book value at the end of the period.</summary>
    public string CumulativeTemporaryDifference { get; init; } = string.Empty;

    /// <summary>Gets the tax credit of the incentive due for the period.</summary>
    public string IncentiveTaxCredit { get; init; } = string.Empty;

    /// <summary>Gets the extra deduction of the incentive for the period.</summary>
    public string IncentiveExtraDeduction { get; init; } = string.Empty;
}

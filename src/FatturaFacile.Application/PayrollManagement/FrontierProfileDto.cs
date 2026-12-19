// <copyright file="FrontierProfileDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>The frontier fiscal profile of an employee with the automatic eligibility check.</summary>
public sealed record FrontierProfileDto
{
    /// <summary>Gets the employee.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the name of the employee.</summary>
    public string EmployeeName { get; init; } = string.Empty;

    /// <summary>Gets the Swiss canton of work.</summary>
    public string? WorkCanton { get; init; }

    /// <summary>Gets the country of residence.</summary>
    public string? ResidenceCountry { get; init; }

    /// <summary>Gets the ISTAT code of the municipality of residence.</summary>
    public string? ResidenceMunicipalityIstat { get; init; }

    /// <summary>Gets the municipality of residence, when it is known.</summary>
    public FrontierMunicipalitySummaryDto? Municipality { get; init; }

    /// <summary>Gets the Swiss permit type.</summary>
    public string? PermitType { get; init; }

    /// <summary>Gets the day the permit expires, as yyyy-MM-dd.</summary>
    public string? PermitValidUntil { get; init; }

    /// <summary>Gets a value indicating whether the worker returns home every day.</summary>
    public bool ReturnsDaily { get; init; }

    /// <summary>Gets the stored regime.</summary>
    public string? Regime { get; init; }

    /// <summary>Gets the day the status starts, as yyyy-MM-dd.</summary>
    public string? StatusValidFrom { get; init; }

    /// <summary>Gets the day the continuous employment starts, as yyyy-MM-dd.</summary>
    public string? ContinuousEmploymentSince { get; init; }

    /// <summary>Gets the withholding tax code.</summary>
    public string? WithholdingTaxCode { get; init; }

    /// <summary>Gets a value indicating whether the Swiss share was already applied to the tax basis.</summary>
    [JsonPropertyName("apply_80_percent_basis")]
    public bool Apply80PercentBasis { get; init; }

    /// <summary>Gets the eligibility check.</summary>
    public FrontierClassification Eligibility { get; init; } = new();
}

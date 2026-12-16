// <copyright file="ReportCompanyDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LiquidityPlanning.Forecast;

/// <summary>The company of the report.</summary>
public sealed record ReportCompanyDto
{
    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the VAT number.</summary>
    public string? TaxId { get; init; }
}

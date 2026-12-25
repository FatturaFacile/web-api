// <copyright file="RecipientDashboardRowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.WithholdingRecipients.Calculation;

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>A recipient on the dashboard.</summary>
public sealed record RecipientDashboardRowDto
{
    /// <summary>Gets the recipient.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the name.</summary>
    public string DisplayName { get; init; } = string.Empty;

    /// <summary>Gets the regime.</summary>
    public string Regime { get; init; } = string.Empty;

    /// <summary>Gets the jurisdiction.</summary>
    public string Jurisdiction { get; init; } = string.Empty;

    /// <summary>Gets the CU causal.</summary>
    public string? CuCausal { get; init; }

    /// <summary>Gets the currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the tax code.</summary>
    public string? TaxCode { get; init; }

    /// <summary>Gets a value indicating whether the recipient is active.</summary>
    public bool IsActive { get; init; }

    /// <summary>Gets the amount paid in the year.</summary>
    public decimal YtdGross { get; init; }

    /// <summary>Gets the withholding and source tax of the year.</summary>
    public decimal YtdWithheld { get; init; }

    /// <summary>Gets the number of payments of the year.</summary>
    public int Payments { get; init; }

    /// <summary>Gets the compliance alert codes.</summary>
    public IReadOnlyList<string> Alerts { get; init; } = [];

    /// <summary>Gets the progress against the statutory limits.</summary>
    public IReadOnlyList<CompensationThreshold> Thresholds { get; init; } = [];
}

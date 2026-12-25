// <copyright file="DscrDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>The debt service coverage ratio of the horizon.</summary>
public sealed record DscrDto
{
    /// <summary>Gets the horizon.</summary>
    public int HorizonMonths { get; init; }

    /// <summary>Gets the expected cash flow.</summary>
    [JsonPropertyName("expected_cash_flow")]
    public string? ExpectedCashFlow { get; init; }

    /// <summary>Gets the opening liquidity.</summary>
    public string? OpeningLiquidity { get; init; }

    /// <summary>Gets the debt service.</summary>
    public string? DebtService { get; init; }

    /// <summary>Gets the ratio.</summary>
    public string? Value { get; init; }
}

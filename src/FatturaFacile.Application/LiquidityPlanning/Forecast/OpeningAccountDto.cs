// <copyright file="OpeningAccountDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LiquidityPlanning.Forecast;

/// <summary>A bank account or cash register that makes up the opening cash.</summary>
public sealed record OpeningAccountDto
{
    /// <summary>Gets the identifier.</summary>
    public string Id { get; init; } = string.Empty;

    /// <summary>Gets the bank name or the cash register code.</summary>
    public string BankName { get; init; } = string.Empty;

    /// <summary>Gets the IBAN, null for a cash register.</summary>
    public string? Iban { get; init; }

    /// <summary>Gets the currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the balance.</summary>
    public string Balance { get; init; } = string.Empty;
}

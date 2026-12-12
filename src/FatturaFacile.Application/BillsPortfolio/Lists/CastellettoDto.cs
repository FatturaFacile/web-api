// <copyright file="CastellettoDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BillsPortfolio.Lists;

/// <summary>The castelletto of a bank account.</summary>
public record CastellettoDto
{
    /// <summary>Gets the bank account.</summary>
    public Guid BankAccountId { get; init; }

    /// <summary>Gets the name of the bank.</summary>
    public string BankName { get; init; } = string.Empty;

    /// <summary>Gets the IBAN.</summary>
    public string Iban { get; init; } = string.Empty;

    /// <summary>Gets the currency of the account.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the ceiling.</summary>
    public decimal CeilingAmount { get; init; }

    /// <summary>Gets what is drawn.</summary>
    public decimal UsedAmount { get; init; }

    /// <summary>Gets what is free.</summary>
    public decimal AvailableAmount { get; init; }

    /// <summary>Gets the utilisation.</summary>
    public decimal UtilizationPercentage { get; init; }

    /// <summary>Gets the traffic light.</summary>
    public string TrafficLight { get; init; } = string.Empty;
}

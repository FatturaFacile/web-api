// <copyright file="ExchangeRateDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>An exchange rate of a perimeter.</summary>
public sealed record ExchangeRateDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the entity of a historical rate.</summary>
    public Guid? NodeId { get; init; }

    /// <summary>Gets the currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the rate type.</summary>
    public string RateType { get; init; } = string.Empty;

    /// <summary>Gets the rate.</summary>
    public string Rate { get; init; } = string.Empty;

    /// <summary>Gets the date of the rate.</summary>
    public DateOnly? RateDate { get; init; }
}

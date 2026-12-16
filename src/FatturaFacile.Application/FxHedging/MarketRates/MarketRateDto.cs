// <copyright file="MarketRateDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FxHedging.MarketRates;

/// <summary>An FX spot or forward point.</summary>
public sealed record MarketRateDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the day the rate is quoted for.</summary>
    public DateOnly RateDate { get; init; }

    /// <summary>Gets the base currency.</summary>
    public string BaseCurrency { get; init; } = string.Empty;

    /// <summary>Gets the quote currency.</summary>
    public string QuoteCurrency { get; init; } = string.Empty;

    /// <summary>Gets the tenor in days; zero is the spot.</summary>
    public int TenorDays { get; init; }

    /// <summary>Gets the rate of one base unit in the quote currency.</summary>
    public decimal Rate { get; init; }

    /// <summary>Gets the swap points.</summary>
    public decimal SwapPoints { get; init; }

    /// <summary>Gets the source.</summary>
    public string Source { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether the rate was typed by a user.</summary>
    public bool IsManual { get; init; }

    /// <summary>Gets the owning tenant, or <see langword="null"/> for a read-only baseline row.</summary>
    public Guid? TenantId { get; init; }
}

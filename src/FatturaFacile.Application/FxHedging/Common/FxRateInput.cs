// <copyright file="FxRateInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FxHedging.Common;

/// <summary>A market rate to store.</summary>
/// <param name="Date">The day the rate is quoted for.</param>
/// <param name="BaseCurrency">The base currency.</param>
/// <param name="QuoteCurrency">The quote currency.</param>
/// <param name="Rate">The rate of one base unit in the quote currency.</param>
/// <param name="TenorDays">The tenor in days, zero for the spot.</param>
/// <param name="SwapPoints">The swap points, or <see langword="null"/> to derive them from the spot.</param>
/// <param name="Source">The source, one of the rate sources of the domain.</param>
public sealed record FxRateInput(DateOnly Date, string BaseCurrency, string QuoteCurrency, decimal Rate, int TenorDays, decimal? SwapPoints, string Source);

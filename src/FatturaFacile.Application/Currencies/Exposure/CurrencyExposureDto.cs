// <copyright file="CurrencyExposureDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Currencies.Exposure;

/// <summary>The currency exposure at a day (Laravel "GetCurrencyExposureHandler").</summary>
/// <param name="AsOf">The day.</param>
/// <param name="FunctionalCurrency">The currency of the books.</param>
/// <param name="Totals">The totals.</param>
/// <param name="Items">The currencies, in alphabetical order.</param>
public sealed record CurrencyExposureDto(DateOnly AsOf, string FunctionalCurrency, CurrencyExposureTotalsDto Totals, IReadOnlyList<CurrencyExposureItemDto> Items);

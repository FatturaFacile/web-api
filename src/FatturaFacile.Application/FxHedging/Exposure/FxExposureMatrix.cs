// <copyright file="FxExposureMatrix.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FxHedging.Exposure;

/// <summary>The exposure per currency and month before the rates to the reporting currency are known.</summary>
/// <param name="Months">The months of the horizon.</param>
/// <param name="Currencies">The exposure per currency, by currency code.</param>
public sealed record FxExposureMatrix(IReadOnlyList<string> Months, IReadOnlyDictionary<string, ExposureCurrencyDto> Currencies);

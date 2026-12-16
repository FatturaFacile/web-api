// <copyright file="GetCurrencyExposureQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Currencies.Exposure;

/// <summary>Gets the exposure per foreign currency at a day.</summary>
/// <param name="AsOf">The day, Y-m-d; today when <see langword="null"/>.</param>
public sealed record GetCurrencyExposureQuery(string? AsOf) : IQuery<CurrencyExposureDto>;

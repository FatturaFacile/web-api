// <copyright file="ListFiscalRatesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AssetManagement.FiscalRates;

/// <summary>Lists the official fiscal depreciation rates (at most 500).</summary>
/// <param name="Jurisdiction">The jurisdiction (CH or IT), or <see langword="null"/>.</param>
/// <param name="SectorCode">The sector code, or <see langword="null"/>.</param>
/// <param name="Search">The text to find in the category code, the category name and the sector name, or <see langword="null"/>.</param>
/// <param name="Locale">The locale of the localized category name.</param>
public sealed record ListFiscalRatesQuery(string? Jurisdiction, string? SectorCode, string? Search, string Locale) : IQuery<IReadOnlyList<FiscalRateDto>>;

// <copyright file="ExportRatesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Currencies.Rates;

/// <summary>Exports every version of the rates of a period, for the audit.</summary>
/// <param name="From">The first day, Y-m-d.</param>
/// <param name="To">The last day, Y-m-d.</param>
/// <param name="Format">"csv" (default) or "xlsx".</param>
public sealed record ExportRatesQuery(string? From, string? To, string? Format) : IQuery<RatesExportDto>;

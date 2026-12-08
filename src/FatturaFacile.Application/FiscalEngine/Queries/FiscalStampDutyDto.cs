// <copyright file="FiscalStampDutyDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FiscalEngine.Queries;

/// <summary>
/// The stamp duty answer of an engine.
/// </summary>
/// <param name="Due">Whether the duty is due.</param>
/// <param name="Amount">The duty with two decimals.</param>
/// <param name="Threshold">The threshold, or <see langword="null"/> where the country has no duty.</param>
/// <param name="Country">The country code.</param>
/// <param name="On">The supply date.</param>
public sealed record FiscalStampDutyDto(bool Due, string Amount, string? Threshold, string Country, DateOnly On);

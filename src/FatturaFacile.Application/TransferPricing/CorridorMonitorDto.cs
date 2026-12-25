// <copyright file="CorridorMonitorDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TransferPricing;

/// <summary>The arm's length corridor monitor of a fiscal year.</summary>
/// <param name="FiscalYear">The fiscal year.</param>
/// <param name="AsOf">The date of the figures.</param>
/// <param name="MonthsElapsed">The months of the year elapsed at that date.</param>
/// <param name="BufferPct">The width of the warning zone.</param>
/// <param name="Entries">One entry per active agreement.</param>
public sealed record CorridorMonitorDto(int FiscalYear, DateOnly AsOf, int MonthsElapsed, decimal BufferPct, IReadOnlyList<CorridorEntryDto> Entries);

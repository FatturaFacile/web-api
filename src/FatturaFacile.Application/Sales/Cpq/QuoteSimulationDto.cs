// <copyright file="QuoteSimulationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Cpq;

/// <summary>
/// The result of a discount and margin what-if on a quote, never saved.
/// </summary>
/// <param name="Mode">The simulation mode.</param>
/// <param name="Current">The figures of the quote as it is.</param>
/// <param name="Simulated">The figures with the global discount applied.</param>
/// <param name="GlobalDiscountPercent">The global discount of the simulation.</param>
/// <param name="Achievable">Whether the simulation reaches what was asked.</param>
public sealed record QuoteSimulationDto(string Mode, MarginTotals Current, MarginTotals Simulated, decimal GlobalDiscountPercent, bool Achievable);

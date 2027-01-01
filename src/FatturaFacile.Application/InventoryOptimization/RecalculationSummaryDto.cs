// <copyright file="RecalculationSummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The recalculation summary dto.</summary>
/// <param name="PeriodYear">The period year.</param>
/// <param name="PeriodMonth">The period month.</param>
/// <param name="Classified">The classified.</param>
/// <param name="Calculated">The calculated.</param>
/// <param name="TransferSuggestions">The transfer suggestions.</param>
public sealed record RecalculationSummaryDto(int PeriodYear, int PeriodMonth, int Classified, int Calculated, int TransferSuggestions);

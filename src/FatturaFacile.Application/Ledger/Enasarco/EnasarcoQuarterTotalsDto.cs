// <copyright file="EnasarcoQuarterTotalsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Enasarco;

/// <summary>
/// The totals of the ENASARCO principal statements of one quarter.
/// </summary>
/// <param name="Quarter">The quarter.</param>
/// <param name="Statements">The number of statements.</param>
/// <param name="Totals">The totals.</param>
public sealed record EnasarcoQuarterTotalsDto(int Quarter, int Statements, EnasarcoTotalsDto Totals);

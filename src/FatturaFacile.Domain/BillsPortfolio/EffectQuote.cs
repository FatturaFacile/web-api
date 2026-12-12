// <copyright file="EffectQuote.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.BillsPortfolio;

/// <summary>
/// The terms of one effect of a list.
/// </summary>
/// <param name="Exposure">The amount drawn on the castelletto.</param>
/// <param name="BankDays">The bank days.</param>
/// <param name="Interest">The discount interest.</param>
/// <param name="Commission">The commission.</param>
/// <param name="Net">The net proceeds.</param>
public sealed record EffectQuote(decimal Exposure, int BankDays, decimal Interest, decimal Commission, decimal Net);

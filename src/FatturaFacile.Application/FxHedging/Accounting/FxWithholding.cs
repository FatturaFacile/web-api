// <copyright file="FxWithholding.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FxHedging.Accounting;

/// <summary>A withholding tax on an income (Laravel "WithholdingResult").</summary>
/// <param name="Rate">The rate, in percent.</param>
/// <param name="Amount">The tax on the income.</param>
/// <param name="Code">The code of the rule that applied.</param>
public sealed record FxWithholding(decimal Rate, decimal Amount, string Code);

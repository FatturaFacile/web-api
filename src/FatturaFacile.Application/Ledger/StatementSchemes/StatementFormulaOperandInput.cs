// <copyright file="StatementFormulaOperandInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.StatementSchemes;

/// <summary>
/// An operand of the formula of a subtotal row as the request states it.
/// </summary>
/// <param name="Row">The code of the row above.</param>
/// <param name="Sign">The sign (1 or -1), or <see langword="null"/>.</param>
public sealed record StatementFormulaOperandInput(string? Row, int? Sign);

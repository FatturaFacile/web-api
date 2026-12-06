// <copyright file="StatementFormulaOperand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// An operand of the formula of a subtotal row: a row above it, added or subtracted.
/// </summary>
/// <param name="Row">The code of the row.</param>
/// <param name="Sign">The sign (1 or -1), or <see langword="null"/> when the formula does not state one.</param>
public sealed record StatementFormulaOperand(string Row, int? Sign);

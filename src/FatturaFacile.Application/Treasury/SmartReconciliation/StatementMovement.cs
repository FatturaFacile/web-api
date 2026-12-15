// <copyright file="StatementMovement.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.SmartReconciliation;

/// <summary>The money of a statement line.</summary>
/// <param name="Amount">The amount (positive).</param>
/// <param name="Fee">The declared bank charges.</param>
/// <param name="Currency">The currency.</param>
/// <param name="IsCredit">Whether money came in.</param>
public sealed record StatementMovement(decimal Amount, decimal Fee, string Currency, bool IsCredit);

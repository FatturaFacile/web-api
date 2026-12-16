// <copyright file="FxScalarMovement.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FxHedging.Pooling;

/// <summary>A movement of the intercompany current account that sets the balance from its value date.</summary>
/// <param name="ValueDate">The value date.</param>
/// <param name="BalanceAfter">The balance after the movement.</param>
public sealed record FxScalarMovement(DateOnly ValueDate, decimal BalanceAfter);

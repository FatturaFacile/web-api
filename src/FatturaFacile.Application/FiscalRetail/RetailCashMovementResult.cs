// <copyright file="RetailCashMovementResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>A recorded movement.</summary>
/// <param name="Movement">The movement.</param>
/// <param name="Created">False when the key was already recorded.</param>
public sealed record RetailCashMovementResult(RetailCashMovementDto Movement, bool Created);

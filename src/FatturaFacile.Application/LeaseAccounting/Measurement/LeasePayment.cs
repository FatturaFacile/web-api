// <copyright file="LeasePayment.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LeaseAccounting.Measurement;

/// <summary>What falls due in one month.</summary>
/// <param name="Period">The month number from commencement.</param>
/// <param name="Advance">The amount due at its start.</param>
/// <param name="Arrears">The amount due at its end.</param>
public sealed record LeasePayment(int Period, decimal Advance, decimal Arrears);

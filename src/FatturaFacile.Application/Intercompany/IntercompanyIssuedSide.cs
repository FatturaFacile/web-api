// <copyright file="IntercompanyIssuedSide.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// The issued document of a pair, as the classification reads it.
/// </summary>
/// <param name="Amount">The gross amount, as a magnitude.</param>
/// <param name="Tax">The tax, as a magnitude.</param>
/// <param name="Currency">The currency.</param>
/// <param name="Date">The date.</param>
/// <param name="ExchangeRate">The frozen rate.</param>
/// <param name="Settlement">Unpaid, partial or paid.</param>
/// <param name="GroupAmount">The amount in the group currency.</param>
public sealed record IntercompanyIssuedSide(decimal Amount, decimal Tax, string Currency, DateOnly Date, decimal? ExchangeRate, string Settlement, decimal GroupAmount);

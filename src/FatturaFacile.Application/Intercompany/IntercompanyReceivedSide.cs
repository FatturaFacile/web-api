// <copyright file="IntercompanyReceivedSide.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// The supplier document of a pair, as the classification reads it.
/// </summary>
/// <param name="Amount">The gross amount, as a magnitude.</param>
/// <param name="Net">The net amount, as a magnitude.</param>
/// <param name="Currency">The currency.</param>
/// <param name="Date">The date.</param>
/// <param name="ExchangeRate">The frozen rate.</param>
/// <param name="Settlement">Unpaid, partial or paid.</param>
/// <param name="Booked">Whether it is posted to the ledger.</param>
/// <param name="GroupAmount">The amount in the group currency.</param>
public sealed record IntercompanyReceivedSide(decimal Amount, decimal Net, string Currency, DateOnly Date, decimal? ExchangeRate, string Settlement, bool Booked, decimal GroupAmount);

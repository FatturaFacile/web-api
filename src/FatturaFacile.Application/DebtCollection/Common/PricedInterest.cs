// <copyright file="PricedInterest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DebtCollection.Common;

/// <summary>The interest due on an open item up to a day, less what an earlier notice already charged.</summary>
/// <param name="Interest">The interest still to charge, never negative.</param>
/// <param name="Days">The days of delay.</param>
/// <param name="RatePercent">The annual rate in percent.</param>
public sealed record PricedInterest(decimal Interest, int Days, decimal RatePercent);

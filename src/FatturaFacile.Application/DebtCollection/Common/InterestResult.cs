// <copyright file="InterestResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DebtCollection.Common;

/// <summary>The late-payment interest of a principal.</summary>
/// <param name="Interest">The interest, to the cent.</param>
/// <param name="Days">The days counted.</param>
/// <param name="RatePercent">The annual rate in force on the calculation date.</param>
/// <param name="Basis">The day-count basis.</param>
/// <param name="Segments">The stretches with one rate each.</param>
public sealed record InterestResult(decimal Interest, int Days, decimal RatePercent, string Basis, IReadOnlyList<InterestSegment> Segments);

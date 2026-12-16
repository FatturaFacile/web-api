// <copyright file="InterestSegment.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DebtCollection.Common;

/// <summary>A stretch of the interest period with one rate.</summary>
/// <param name="From">The first day.</param>
/// <param name="To">The last day.</param>
/// <param name="Days">The days counted.</param>
/// <param name="RatePercent">The annual rate in percent.</param>
/// <param name="Interest">The interest of the stretch, to the cent.</param>
public sealed record InterestSegment(DateOnly From, DateOnly To, int Days, decimal RatePercent, decimal Interest);

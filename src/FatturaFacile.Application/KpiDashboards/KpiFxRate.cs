// <copyright file="KpiFxRate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.KpiDashboards;

/// <summary>The rate applied to show accounting amounts in the display currency.</summary>
/// <param name="Rate">The display units of one accounting unit; 1 when unavailable.</param>
/// <param name="Kind">"average" for flows, "closing" for positions.</param>
/// <param name="From">The accounting currency.</param>
/// <param name="To">The display currency.</param>
/// <param name="AsOf">The day of the rate.</param>
/// <param name="Available">Whether a published rate was found.</param>
public sealed record KpiFxRate(decimal Rate, string Kind, string From, string To, DateOnly? AsOf, bool Available);

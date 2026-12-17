// <copyright file="RunParameters.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MrpPlanning.Engine;

/// <summary>The settings of a run.</summary>
/// <param name="Today">The first day of the plan.</param>
/// <param name="HorizonDays">The horizon.</param>
/// <param name="Finite">Whether capacity is finite.</param>
/// <param name="Backward">Whether dates are counted back from the need date.</param>
/// <param name="IncludeCustoms">Whether customs days apply.</param>
/// <param name="ApplyShutdowns">Whether supplier shutdowns apply.</param>
/// <param name="TenantCountry">The home country.</param>
public sealed record RunParameters(
    DateOnly Today,
    int HorizonDays,
    bool Finite,
    bool Backward,
    bool IncludeCustoms,
    bool ApplyShutdowns,
    string TenantCountry)
{
    /// <summary>Gets the last day of the horizon.</summary>
    public DateOnly HorizonEnd => Today.AddDays(HorizonDays);
}

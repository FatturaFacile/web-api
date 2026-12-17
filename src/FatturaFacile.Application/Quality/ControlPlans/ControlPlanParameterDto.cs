// <copyright file="ControlPlanParameterDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Quality.ControlPlans;

/// <summary>A parameter of a control plan.</summary>
public sealed record ControlPlanParameterDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the position.</summary>
    public int Sequence { get; init; }

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the check type.</summary>
    public string CheckType { get; init; } = string.Empty;

    /// <summary>Gets the nominal value.</summary>
    public decimal? NominalValue { get; init; }

    /// <summary>Gets the lower limit.</summary>
    public decimal? LowerLimit { get; init; }

    /// <summary>Gets the upper limit.</summary>
    public decimal? UpperLimit { get; init; }

    /// <summary>Gets the unit.</summary>
    public string? Unit { get; init; }

    /// <summary>Gets a value indicating whether the parameter is critical.</summary>
    public bool IsCritical { get; init; }

    /// <summary>Gets the kind of instrument.</summary>
    public string? InstrumentType { get; init; }
}

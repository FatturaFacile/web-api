// <copyright file="ControlPlanParameterLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Quality.ControlPlans;

/// <summary>A parameter sent with a control plan.</summary>
public sealed record ControlPlanParameterLine
{
    /// <summary>Gets the name.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the check type.</summary>
    public Optional<string?> CheckType { get; init; }

    /// <summary>Gets the nominal value.</summary>
    public Optional<decimal?> NominalValue { get; init; }

    /// <summary>Gets the lower limit.</summary>
    public Optional<decimal?> LowerLimit { get; init; }

    /// <summary>Gets the upper limit.</summary>
    public Optional<decimal?> UpperLimit { get; init; }

    /// <summary>Gets the unit.</summary>
    public Optional<string?> Unit { get; init; }

    /// <summary>Gets a value indicating whether the parameter is critical.</summary>
    public Optional<bool?> IsCritical { get; init; }

    /// <summary>Gets the kind of instrument.</summary>
    public Optional<string?> InstrumentType { get; init; }

    /// <summary>Gets the position.</summary>
    public Optional<int?> Sequence { get; init; }
}

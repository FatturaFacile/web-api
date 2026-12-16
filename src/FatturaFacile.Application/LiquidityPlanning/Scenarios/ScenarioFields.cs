// <copyright file="ScenarioFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.LiquidityPlanning.Common;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.LiquidityPlanning.Scenarios;

/// <summary>The fields shared by the creation and the change of a what-if scenario (Laravel "ScenarioRequest").</summary>
public abstract record ScenarioFields
{
    /// <summary>Gets the name (up to 120 characters).</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the description (up to 2000 characters).</summary>
    public Optional<string?> Description { get; init; }

    /// <summary>Gets the levers; at least one must be sent.</summary>
    public Optional<LeversInput?> Levers { get; init; }
}

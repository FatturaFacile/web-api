// <copyright file="RoutingStep.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MrpPlanning.Engine;

/// <summary>An internal operation of the effective routing.</summary>
/// <param name="Sequence">The sequence.</param>
/// <param name="WorkCenterId">The work center.</param>
/// <param name="SetupMinutes">The setup and teardown minutes.</param>
/// <param name="RunMinutesPerUnit">The run minutes per unit.</param>
public sealed record RoutingStep(
    int Sequence,
    Guid WorkCenterId,
    decimal SetupMinutes,
    decimal RunMinutesPerUnit)
{
    /// <summary>The whole minutes needed for a quantity.</summary>
    /// <param name="quantity">The quantity.</param>
    /// <returns>The minutes, rounded up.</returns>
    public int MinutesFor(decimal quantity) => (int)Math.Ceiling(SetupMinutes + (RunMinutesPerUnit * quantity));
}

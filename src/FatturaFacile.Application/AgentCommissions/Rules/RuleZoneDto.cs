// <copyright file="RuleZoneDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AgentCommissions;

namespace FatturaFacile.Application.AgentCommissions.Rules;

/// <summary>
/// The zone of a rule.
/// </summary>
/// <param name="Id">The zone.</param>
/// <param name="Code">The code.</param>
/// <param name="Name">The name.</param>
public sealed record RuleZoneDto(Guid Id, string Code, string Name)
{
    /// <summary>Builds the summary of a zone.</summary>
    /// <param name="zone">The zone.</param>
    /// <returns>The summary.</returns>
    public static RuleZoneDto From(CommissionZone zone)
    {
        ArgumentNullException.ThrowIfNull(zone);
        return new RuleZoneDto(zone.Id, zone.Code, zone.Name);
    }
}

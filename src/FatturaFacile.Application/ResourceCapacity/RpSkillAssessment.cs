// <copyright file="RpSkillAssessment.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>How one employee meets the skill requirements of a booking.</summary>
/// <param name="Matched">The requirements that are met.</param>
/// <param name="Blockers">The reasons why the others are not.</param>
/// <param name="LevelRatio">The average of level over five of the matched skills, zero when nothing matches.</param>
public sealed record RpSkillAssessment(IReadOnlyList<RpMatchedSkillDto> Matched, IReadOnlyList<RpBlockerDto> Blockers, decimal LevelRatio)
{
    /// <summary>Gets a value indicating whether nothing blocks the employee.</summary>
    public bool IsEligible => Blockers.Count == 0;
}

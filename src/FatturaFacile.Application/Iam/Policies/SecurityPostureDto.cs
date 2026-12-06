// <copyright file="SecurityPostureDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Policies;

/// <summary>
/// The security posture of a tenant: a score out of 100 and the checks behind it.
/// </summary>
/// <param name="Score">The score, 0 to 100.</param>
/// <param name="Grade">The grade, "A" (best) to "E".</param>
/// <param name="Checks">The checks.</param>
/// <param name="Mfa">The second factor coverage.</param>
public sealed record SecurityPostureDto(int Score, string Grade, IReadOnlyList<SecurityPostureDto.Check> Checks, SecurityPostureDto.MfaCoverage Mfa)
{
    /// <summary>
    /// One posture check.
    /// </summary>
    /// <param name="Key">The check key.</param>
    /// <param name="Passed">Whether the tenant satisfies it.</param>
    /// <param name="Weight">The points it is worth.</param>
    public sealed record Check(string Key, bool Passed, int Weight);

    /// <summary>
    /// The second factor coverage of the active members.
    /// </summary>
    /// <param name="Members">The active members.</param>
    /// <param name="Enrolled">The active members with a second factor.</param>
    /// <param name="CoveragePercent">The share of enrolled members, in percent.</param>
    public sealed record MfaCoverage(int Members, int Enrolled, int CoveragePercent);
}

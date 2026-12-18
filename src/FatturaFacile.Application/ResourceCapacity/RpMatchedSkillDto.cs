// <copyright file="RpMatchedSkillDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>A skill requirement an employee meets.</summary>
/// <param name="SkillId">The skill.</param>
/// <param name="SkillName">The skill name.</param>
/// <param name="Level">The proficiency of the employee.</param>
/// <param name="MinLevel">The proficiency the booking asks for.</param>
/// <param name="ValidUntilDate">The last day the skill is valid.</param>
/// <param name="CertificationStatus">The certificate state: not_required, valid, missing or expired.</param>
public sealed record RpMatchedSkillDto(Guid SkillId, string SkillName, int Level, int MinLevel, DateOnly? ValidUntilDate, string CertificationStatus);

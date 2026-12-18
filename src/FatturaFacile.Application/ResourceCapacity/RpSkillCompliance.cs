// <copyright file="RpSkillCompliance.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ResourceCapacity;

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>
/// Checks employees against skill requirements: the skill must be held at the minimum proficiency, valid through the whole period,
/// and a skill that requires a certification also needs a valid safety certificate.
/// </summary>
/// <param name="skills">The skills.</param>
/// <param name="profiles">The skill profiles.</param>
/// <remarks>No register of safety certificates exists yet, so a required certificate is always missing.</remarks>
public sealed class RpSkillCompliance(IRepository<RpSkill> skills, IRepository<RpEmployeeSkillProfile> profiles)
{
    /// <summary>Assesses employees against the requirements of a booking.</summary>
    /// <param name="employeeIds">The employees.</param>
    /// <param name="requirements">The requirements.</param>
    /// <param name="end">The last day of the period, the day the skills must still be valid.</param>
    /// <param name="requireValidCertificates">Whether the certificates of the skills that need one count.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The assessments by employee.</returns>
    public Task<IReadOnlyDictionary<Guid, RpSkillAssessment>> AssessAsync(
        IReadOnlyCollection<Guid> employeeIds,
        IReadOnlyList<RpRequirement> requirements,
        DateOnly end,
        bool requireValidCertificates,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(employeeIds);
        ArgumentNullException.ThrowIfNull(requirements);
        return AssessCoreAsync(employeeIds, requirements, end, requireValidCertificates, cancellationToken);
    }

    /// <summary>The non blocking findings of a booking: skills the employee lacks or whose proficiency or certificate has lapsed.</summary>
    /// <param name="employeeId">The employee.</param>
    /// <param name="skillIds">The skills the booking needs.</param>
    /// <param name="end">The last day of the period.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The warnings.</returns>
    public Task<IReadOnlyList<RpIssueDto>> WarningsAsync(Guid employeeId, IReadOnlyList<Guid> skillIds, DateOnly end, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(skillIds);
        return WarningsCoreAsync(employeeId, skillIds, end, cancellationToken);
    }

    private static RpSkillAssessment Assess(
        Guid employeeId,
        IReadOnlyList<RpRequirement> requirements,
        Dictionary<Guid, RpSkill> skills,
        Dictionary<(Guid EmployeeId, Guid SkillId), RpEmployeeSkillProfile> held,
        DateOnly end,
        bool requireValidCertificates)
    {
        var matched = new List<RpMatchedSkillDto>();
        var blockers = new List<RpBlockerDto>();
        var ratios = new List<decimal>();
        foreach (var requirement in requirements)
        {
            _ = skills.TryGetValue(requirement.SkillId, out var skill);
            _ = held.TryGetValue((employeeId, requirement.SkillId), out var profile);
            if (skill is null || profile is null)
            {
                blockers.Add(Blocker("skill_missing", requirement.SkillId, ("skill_name", skill?.SkillName)));
                continue;
            }

            if (profile.ProficiencyLevel < requirement.MinLevel)
            {
                blockers.Add(Blocker("proficiency_too_low", requirement.SkillId, ("skill_name", skill.SkillName), ("level", profile.ProficiencyLevel), ("min_level", requirement.MinLevel)));
                continue;
            }

            if (profile.ValidUntilDate is { } until && until < end)
            {
                blockers.Add(Blocker("skill_expired", requirement.SkillId, ("skill_name", skill.SkillName), ("valid_until_date", Iso(until))));
                continue;
            }

            if (requireValidCertificates && skill.RequiresCertification && skill.CertificationCode is not null)
            {
                blockers.Add(Blocker("certificate_missing", requirement.SkillId, ("skill_name", skill.SkillName), ("certification_code", skill.CertificationCode), ("valid_until_date", null)));
                continue;
            }

            ratios.Add(profile.ProficiencyLevel / 5m);
            matched.Add(new RpMatchedSkillDto(
                requirement.SkillId,
                skill.SkillName,
                profile.ProficiencyLevel,
                requirement.MinLevel,
                profile.ValidUntilDate,
                RpCertificationStatuses.NotRequired));
        }

        return new RpSkillAssessment(matched, blockers, ratios.Count == 0 ? 0m : ratios.Average());
    }

    private static string Iso(DateOnly day) => day.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    private static RpBlockerDto Blocker(string code, Guid skillId, params (string Name, object? Value)[] parameters) =>
        new(code, skillId, parameters.ToDictionary(p => p.Name, p => p.Value, StringComparer.Ordinal));

    private async Task<IReadOnlyDictionary<Guid, RpSkillAssessment>> AssessCoreAsync(
        IReadOnlyCollection<Guid> employeeIds,
        IReadOnlyList<RpRequirement> requirements,
        DateOnly end,
        bool requireValidCertificates,
        CancellationToken cancellationToken)
    {
        if (employeeIds.Count == 0)
        {
            return new Dictionary<Guid, RpSkillAssessment>();
        }

        var skillIds = requirements.Select(r => r.SkillId).Distinct().ToList();
        var employees = employeeIds.ToList();
        var found = (await skills.ListAsync(s => skillIds.Contains(s.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(s => s.Id);
        var held = (await profiles.ListAsync(p => employees.Contains(p.EmployeeId) && skillIds.Contains(p.SkillId), cancellationToken).ConfigureAwait(false))
            .GroupBy(p => (p.EmployeeId, p.SkillId))
            .ToDictionary(g => g.Key, g => g.First());
        var assessments = new Dictionary<Guid, RpSkillAssessment>();
        foreach (var employeeId in employees)
        {
            assessments[employeeId] = Assess(employeeId, requirements, found, held, end, requireValidCertificates);
        }

        return assessments;
    }

    private async Task<IReadOnlyList<RpIssueDto>> WarningsCoreAsync(Guid employeeId, IReadOnlyList<Guid> skillIds, DateOnly end, CancellationToken cancellationToken)
    {
        if (skillIds.Count == 0)
        {
            return [];
        }

        var requirements = skillIds.Select(id => new RpRequirement(id, 1)).ToList();
        var assessment = (await AssessAsync([employeeId], requirements, end, requireValidCertificates: true, cancellationToken).ConfigureAwait(false))[employeeId];
        return
        [
            .. assessment.Blockers.Select(b => new RpIssueDto(
                b.Code,
                new Dictionary<string, object?>(StringComparer.Ordinal) { ["skill_id"] = b.SkillId }.Concat(b.Params).ToDictionary(p => p.Key, p => p.Value, StringComparer.Ordinal))),
        ];
    }
}

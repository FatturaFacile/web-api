// <copyright file="RpProfileViews.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ResourceCapacity;

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>Completes profiles with the employee, the skill and the state of the required certificate.</summary>
/// <param name="employees">The employees.</param>
/// <param name="skills">The skills.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="clock">The clock.</param>
/// <remarks>No register of safety certificates exists yet, so a required certificate is reported as missing.</remarks>
public sealed class RpProfileViews(IRepository<Employee> employees, IRepository<RpSkill> skills, IMapper mapper, TimeProvider clock)
{
    /// <summary>Builds the views in the order of the profiles.</summary>
    /// <param name="profiles">The profiles.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The views.</returns>
    public Task<IReadOnlyList<RpProfileDto>> BuildAsync(IReadOnlyList<RpEmployeeSkillProfile> profiles, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(profiles);
        return BuildCoreAsync(profiles, cancellationToken);
    }

    private async Task<IReadOnlyList<RpProfileDto>> BuildCoreAsync(IReadOnlyList<RpEmployeeSkillProfile> profiles, CancellationToken cancellationToken)
    {
        var employeeIds = profiles.Select(p => p.EmployeeId).Distinct().ToList();
        var skillIds = profiles.Select(p => p.SkillId).Distinct().ToList();
        var names = (await employees.ListAsync(e => employeeIds.Contains(e.Id), cancellationToken).ConfigureAwait(false))
            .ToDictionary(e => e.Id, e => e.FullName);
        var found = (await skills.ListAsync(s => skillIds.Contains(s.Id), cancellationToken).ConfigureAwait(false))
            .ToDictionary(s => s.Id);
        var today = DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime);

        return [.. profiles.Select(profile => View(profile, names.GetValueOrDefault(profile.EmployeeId), found.GetValueOrDefault(profile.SkillId), today))];
    }

    private RpProfileDto View(RpEmployeeSkillProfile profile, string? employeeName, RpSkill? skill, DateOnly today)
    {
        var required = skill?.RequiresCertification == true;
        return mapper.Map<RpProfileDto>(profile) with
        {
            EmployeeName = employeeName,
            SkillName = skill?.SkillName,
            Category = skill?.Category,
            IsValid = profile.ValidUntilDate is not { } until || until >= today,
            RequiresCertification = required,
            CertificationCode = required ? skill!.CertificationCode : null,
            CertificationStatus = required ? RpCertificationStatuses.Missing : RpCertificationStatuses.NotRequired,
        };
    }
}

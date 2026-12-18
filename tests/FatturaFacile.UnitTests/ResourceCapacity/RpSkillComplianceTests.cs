// <copyright file="RpSkillComplianceTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Linq.Expressions;
using FatturaFacile.Application.ResourceCapacity;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ResourceCapacity;

namespace FatturaFacile.UnitTests.ResourceCapacity;

/// <summary>The skill requirements of a booking against the skill matrix.</summary>
public sealed class RpSkillComplianceTests
{
    private static readonly DateOnly End = new(2026, 6, 30);

    /// <summary>Every kind of shortfall is a blocker with a stable code, and what is met is matched.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Assess_ReportsBlockersAndMatches()
    {
        var csharp = Skill("C#");
        var sql = Skill("SQL");
        var legacy = Skill("COBOL");
        var crane = Skill("Crane", certificate: "CRANE");
        var absent = Skill("Rust");
        var employee = Guid.NewGuid();
        var compliance = Compliance(
            [csharp, sql, legacy, crane, absent],
            [
                Profile(employee, csharp, 4, validUntil: null),
                Profile(employee, sql, 2, validUntil: null),
                Profile(employee, legacy, 5, validUntil: new DateOnly(2026, 6, 29)),
                Profile(employee, crane, 3, validUntil: new DateOnly(2026, 6, 30)),
            ]);
        var requirements = new[]
        {
            new RpRequirement(csharp.Id, 3),
            new RpRequirement(sql.Id, 3),
            new RpRequirement(legacy.Id, 1),
            new RpRequirement(crane.Id, 1),
            new RpRequirement(absent.Id, 1),
            new RpRequirement(Guid.NewGuid(), 1),
        };

        var strict = (await compliance.AssessAsync([employee], requirements, End, requireValidCertificates: true, CancellationToken.None))[employee];
        var lenient = (await compliance.AssessAsync([employee], requirements, End, requireValidCertificates: false, CancellationToken.None))[employee];

        Assert.False(strict.IsEligible);
        Assert.Equal(["proficiency_too_low", "skill_expired", "certificate_missing", "skill_missing", "skill_missing"], strict.Blockers.Select(b => b.Code));
        Assert.Equal("CRANE", strict.Blockers[2].Params["certification_code"]);
        Assert.Equal("2026-06-29", strict.Blockers[1].Params["valid_until_date"]);
        Assert.Equal(csharp.Id, Assert.Single(strict.Matched).SkillId);
        Assert.Equal(0.8m, strict.LevelRatio);
        Assert.Equal(2, lenient.Matched.Count);
        Assert.Equal(RpCertificationStatuses.NotRequired, lenient.Matched[1].CertificationStatus);
        Assert.Equal(0.7m, lenient.LevelRatio);
        Assert.Empty(await compliance.AssessAsync([], requirements, End, requireValidCertificates: true, CancellationToken.None));
    }

    /// <summary>An employee that meets every requirement is eligible with the average level.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Assess_AnEmployeeThatFits_IsEligible()
    {
        var csharp = Skill("C#");
        var employee = Guid.NewGuid();
        var compliance = Compliance([csharp], [Profile(employee, csharp, 5, validUntil: null)]);

        var fits = (await compliance.AssessAsync([employee], [new RpRequirement(csharp.Id, 5)], End, requireValidCertificates: true, CancellationToken.None))[employee];
        var nothing = (await compliance.AssessAsync([employee], [], End, requireValidCertificates: true, CancellationToken.None))[employee];

        Assert.True(fits.IsEligible);
        Assert.Equal(1m, fits.LevelRatio);
        Assert.True(nothing.IsEligible);
        Assert.Equal(0m, nothing.LevelRatio);
    }

    /// <summary>The warnings of a booking carry the skill and the values of each lapse.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Warnings_AreTheBlockersOfTheRequiredSkills()
    {
        var csharp = Skill("C#");
        var missing = Skill("Rust");
        var employee = Guid.NewGuid();
        var compliance = Compliance([csharp, missing], [Profile(employee, csharp, 1, validUntil: new DateOnly(2020, 1, 1))]);

        var warnings = await compliance.WarningsAsync(employee, [csharp.Id, missing.Id], End, CancellationToken.None);
        var none = await compliance.WarningsAsync(employee, [], End, CancellationToken.None);

        Assert.Equal(["skill_expired", "skill_missing"], warnings.Select(w => w.Code));
        Assert.Equal(csharp.Id, warnings[0].Params["skill_id"]);
        Assert.Equal("Rust", warnings[1].Params["skill_name"]);
        Assert.Empty(none);
    }

    private static RpSkill Skill(string name, string? certificate = null) => new()
    {
        Category = "Test",
        SkillName = name,
        RequiresCertification = certificate is not null,
        CertificationCode = certificate,
    };

    private static RpEmployeeSkillProfile Profile(Guid employee, RpSkill skill, int level, DateOnly? validUntil) => new()
    {
        EmployeeId = employee,
        SkillId = skill.Id,
        ProficiencyLevel = level,
        ValidUntilDate = validUntil,
    };

    private static RpSkillCompliance Compliance(IReadOnlyList<RpSkill> skills, IReadOnlyList<RpEmployeeSkillProfile> profiles)
    {
        var skillRepository = new Mock<IRepository<RpSkill>>();
        _ = skillRepository
            .Setup(r => r.ListAsync(It.IsAny<Expression<Func<RpSkill, bool>>?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(skills);
        var profileRepository = new Mock<IRepository<RpEmployeeSkillProfile>>();
        _ = profileRepository
            .Setup(r => r.ListAsync(It.IsAny<Expression<Func<RpEmployeeSkillProfile, bool>>?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(profiles);
        return new RpSkillCompliance(skillRepository.Object, profileRepository.Object);
    }
}

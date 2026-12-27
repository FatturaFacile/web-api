// <copyright file="GovernanceSodTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Governance;
using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Governance;
using FatturaFacile.Domain.Platform;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Governance;

/// <summary>The duties of a membership, the standard rules and their formats.</summary>
public sealed class GovernanceSodTests
{
    private static readonly ModulePermission[] Modules =
    [
        new("treasury", ModuleAccessLevel.Write, [TenantRoles.Accountant]),
        new("hr", ModuleAccessLevel.Read, [TenantRoles.Wildcard]),
    ];

    /// <summary>Duties come from the role and from the granted permissions.</summary>
    [Fact]
    public void Duties_JoinTheRoleAndTheGrants()
    {
        var held = SodDuties.Of(TenantRoles.Accountant, ["gl.journals.post"], Modules);

        Assert.True(held.Holds("treasury.write"));
        Assert.True(held.Holds("hr.read"));
        Assert.True(held.Holds("gl.journals.post"));
        Assert.True(held.Holds("gl.journals.*"));
        Assert.False(held.Holds("payroll.write"));
        Assert.False(held.Holds("payroll.*"));
    }

    /// <summary>A wildcard holds what it covers and a denial removes it.</summary>
    [Fact]
    public void Duties_HonorWildcardsAndDenials()
    {
        var held = SodDuties.Of(TenantRoles.Accountant, ["payroll.*", "deny:treasury"], Modules);

        Assert.True(held.Holds("payroll.write"));
        Assert.False(held.Holds("treasury.write"));
        Assert.True(SodDuties.Of(TenantRoles.Member, ["*"], Modules).Holds("anything.write"));
    }

    /// <summary>Only owners and administrators are exempt.</summary>
    [Fact]
    public void OwnersAndAdministrators_AreExempt()
    {
        Assert.True(SodDuties.IsExempt(TenantRoles.Owner));
        Assert.True(SodDuties.IsExempt(TenantRoles.Admin));
        Assert.False(SodDuties.IsExempt(TenantRoles.Accountant));
    }

    /// <summary>A blocking rule refuses the assignment until an exception covers it; a warning is only recorded.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Assignment_IsRefusedUntilAnExceptionCoversIt()
    {
        var (tenant, user) = (Guid.NewGuid(), Guid.NewGuid());
        var rule = new GovSodRule { Code = "T-1", DutiesA = ["test.pay"], DutiesB = ["test.buy"], Severity = GovSodSeverities.Block };
        rule.AssignTenant(tenant);
        var exceptions = new InMemoryRepository<GovSodWaiver>();
        var register = new InMemoryRepository<GovSodViolation>();
        var sod = GovernanceSodFixtures.Create(new InMemoryRepository<GovSodRule>([rule]), exceptions, register);

        await Assert.ThrowsAsync<FieldRuleViolationException>(() => sod.ReviewAssignmentAsync(tenant, user, TenantRoles.Member, ["test.pay", "test.buy"], CancellationToken.None));
        await sod.ReviewAssignmentAsync(tenant, user, TenantRoles.Owner, ["test.pay", "test.buy"], CancellationToken.None);
        Assert.Empty(register.Items);

        var waiver = new GovSodWaiver { RuleId = rule.Id, UserId = user, ExpiresAt = new DateOnly(2027, 6, 30) };
        waiver.AssignTenant(tenant);
        exceptions.Items.Add(waiver);
        await sod.ReviewAssignmentAsync(tenant, user, TenantRoles.Member, ["test.pay", "test.buy"], CancellationToken.None);

        var violation = Assert.Single(register.Items);
        Assert.Equal(GovSodViolationStatuses.Excepted, violation.Status);
        Assert.Equal(waiver.Id, violation.ExceptionId);
    }

    /// <summary>The standard rules have distinct codes and valid duties.</summary>
    [Fact]
    public void Catalog_IsWellFormed()
    {
        Assert.Equal(SodRuleCatalog.All.Count, SodRuleCatalog.All.Select(r => r.Code).Distinct(StringComparer.Ordinal).Count());
        Assert.All(SodRuleCatalog.All, r => Assert.Matches(GovSodRuleFormats.Code, r.Code));
        Assert.All(SodRuleCatalog.All.SelectMany(r => r.DutiesA.Concat(r.DutiesB)), d => Assert.True(GovSodRuleFormats.IsDuty(d)));
        Assert.False(GovSodRuleFormats.IsDuty("has space"));
        Assert.False(GovSodRuleFormats.IsDuty(string.Empty));
    }

    /// <summary>An exception covers its last day and nothing after a revocation.</summary>
    [Fact]
    public void Exception_IsActiveUntilExpiryOrRevocation()
    {
        var day = new DateOnly(2027, 1, 10);
        var waiver = new GovSodWaiver { ExpiresAt = day };

        Assert.True(waiver.IsActiveOn(day));
        Assert.False(waiver.IsActiveOn(day.AddDays(1)));
        waiver.RevokedAt = DateTime.UtcNow;
        Assert.False(waiver.IsActiveOn(day));
    }
}

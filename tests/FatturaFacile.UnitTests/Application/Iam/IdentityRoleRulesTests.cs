// <copyright file="IdentityRoleRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Iam.Roles;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;

namespace FatturaFacile.UnitTests.Application.Iam;

/// <summary>The permission catalogue, the attribute-based rules and the grant guard.</summary>
public sealed class IdentityRoleRulesTests
{
    /// <summary>Owners and administrators hold every key, others their defaults.</summary>
    [Fact]
    public void Catalog_GivesDefaultsAndWildcards()
    {
        Assert.Equal(PermissionCatalog.Keys, PermissionCatalog.DefaultsFor(TenantRoles.Owner));
        Assert.Contains("ledger.journals.post", PermissionCatalog.DefaultsFor(TenantRoles.Accountant));
        Assert.DoesNotContain(PermissionCatalog.RolesView, PermissionCatalog.DefaultsFor(TenantRoles.Accountant));
        Assert.True(PermissionCatalog.Grants([PermissionCatalog.Wildcard], PermissionCatalog.RolesView));
        Assert.True(PermissionCatalog.Grants(["settings.*"], PermissionCatalog.RolesView));
        Assert.False(PermissionCatalog.Grants(["crm.*"], PermissionCatalog.RolesView));
        Assert.True(SystemRoleRanks.Of(TenantRoles.Owner) > SystemRoleRanks.Of(TenantRoles.Admin));
        Assert.Equal(0, SystemRoleRanks.Of("custom"));
    }

    /// <summary>A matching deny refuses; allow rules require a match; a missing attribute never matches.</summary>
    /// <param name="effect">The effect.</param>
    /// <param name="operator">The operator.</param>
    /// <param name="value">The compared value as JSON.</param>
    /// <param name="allowed">The expected decision for the hour 10.</param>
    [Theory]
    [InlineData("deny", "==", "10", false)]
    [InlineData("deny", "!=", "10", true)]
    [InlineData("deny", "<", "11", false)]
    [InlineData("deny", "<=", "9", true)]
    [InlineData("allow", ">", "9", true)]
    [InlineData("allow", ">=", "11", false)]
    [InlineData("allow", "in", "[9,10]", true)]
    [InlineData("allow", "not_in", "[9,10]", false)]
    public void Abac_AppliesTheOperators(string effect, string @operator, string value, bool allowed)
    {
        var rule = Rule("context.hour", effect, @operator, value);
        var context = new Dictionary<string, string?>(StringComparer.Ordinal) { ["context.hour"] = "10" };

        Assert.Equal(allowed, AbacEvaluator.Allows("p", [rule], context));
        Assert.Equal(string.Equals(effect, "deny", StringComparison.Ordinal), AbacEvaluator.Allows("p", [rule], new Dictionary<string, string?>(StringComparer.Ordinal)));
        Assert.True(AbacEvaluator.Allows("other", [rule], context));
    }

    /// <summary>Unknown permissions and permissions the actor lacks cannot be granted.</summary>
    [Fact]
    public void Grants_NeedAKnownHeldPermission()
    {
        var held = new EffectiveAccess(["crm.contacts.view"], [], []);

        RoleWriter.EnsureGrantable(["crm.contacts.view"], held);
        Assert.Throws<ConflictException>(() => RoleWriter.EnsureGrantable(["a.b.view"], held));
        Assert.Throws<ForbiddenAccessException>(() => RoleWriter.EnsureGrantable([PermissionCatalog.RolesView], held));
    }

    /// <summary>The validators refuse incomplete bodies.</summary>
    [Fact]
    public void Validators_RefuseIncompleteBodies()
    {
        var id = Guid.NewGuid();

        Assert.False(new CreateRoleCommandValidator().Validate(new CreateRoleCommand(new RoleInput(null, null, null))).IsValid);
        Assert.True(new UpdateRoleCommandValidator().Validate(new UpdateRoleCommand(id, new RoleInput(null, null, null), null)).IsValid);
        Assert.False(new CloneRoleCommandValidator().Validate(new CloneRoleCommand(id, string.Empty)).IsValid);
        Assert.False(new SaveRoleAbacRulesCommandValidator().Validate(new SaveRoleAbacRulesCommand(id, new AbacRulesInput(null))).IsValid);
        Assert.False(new SaveRoleFieldPoliciesCommandValidator().Validate(new SaveRoleFieldPoliciesCommand(id, new FieldPoliciesInput([new FieldPolicyInput("r", "f", "x", null)]))).IsValid);
        Assert.False(new AssignUserRolesCommandValidator().Validate(new AssignUserRolesCommand(id, new AssignRolesInput([], null))).IsValid);
    }

    private static RoleAbacRuleDto Rule(string attribute, string effect, string @operator, string value)
    {
        using var document = JsonDocument.Parse(value);
        return new RoleAbacRuleDto("p", effect, [new AbacConditionDto(attribute, @operator, document.RootElement.Clone())]);
    }
}

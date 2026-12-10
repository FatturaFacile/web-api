// <copyright file="AdminSupportTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Platform.Admin;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;

namespace FatturaFacile.UnitTests.Application.Platform.Admin;

public sealed class AdminSupportTests
{
    [Fact]
    public void Catalog_ListsRolesLevelsAndPlans()
    {
        Assert.Contains("owner", AdminAccessCatalog.Roles);
        Assert.Equal(11, AdminAccessCatalog.Roles.Count);
        Assert.Equal(["default", "blocked", "read", "write"], AdminAccessCatalog.Levels);
        Assert.Equal(["starter", "standard", "professional", "enterprise"], AdminAccessCatalog.PlanCodes);
        Assert.Equal(new AccessPlanDefinition("standard", 10, 3), AdminAccessCatalog.FindPlan("standard"));
        Assert.Null(AdminAccessCatalog.FindPlan("enterprise")!.MaxUsers);
        Assert.Null(AdminAccessCatalog.FindPlan("nope"));
        Assert.Null(AdminAccessCatalog.FindPlan(null));
    }

    [Fact]
    public void LevelsOf_ReadsEveryLevel()
    {
        string[] permissions = ["deny:crm", "sales.write", "deny:hr.write", "stock.read", "other.read"];

        var levels = MemberAccessLevels.LevelsOf(permissions, ["crm", "sales", "hr", "stock", "none"]);

        Assert.Equal("blocked", levels["crm"]);
        Assert.Equal("write", levels["sales"]);
        Assert.Equal("read", levels["hr"]);
        Assert.Equal("read", levels["stock"]);
        Assert.False(levels.ContainsKey("none"));
        Assert.False(levels.ContainsKey("other"));
    }

    [Fact]
    public void Apply_ReplacesTheTokensOfTheTouchedModulesOnly()
    {
        var result = MemberAccessLevels.Apply(
            ["deny:crm", "sales.read", "sales.write", "keep.me"],
            new Dictionary<string, string?>(StringComparer.Ordinal)
            {
                ["crm"] = "write",
                ["sales"] = "blocked",
                ["hr"] = "read",
                ["stock"] = "default",
                ["odd"] = null,
            });

        Assert.Equal(["keep.me", "crm.read", "crm.write", "deny:sales", "hr.read", "deny:hr.write"], result);
    }

    [Fact]
    public void Helpers_RejectNulls()
    {
        _ = Assert.Throws<ArgumentNullException>(() => MemberAccessLevels.LevelsOf(null!, []));
        _ = Assert.Throws<ArgumentNullException>(() => MemberAccessLevels.LevelsOf([], null!));
        _ = Assert.Throws<ArgumentNullException>(() => MemberAccessLevels.Apply(null!, new Dictionary<string, string?>()));
        _ = Assert.Throws<ArgumentNullException>(() => MemberAccessLevels.Apply([], null!));
        _ = Assert.Throws<ArgumentNullException>(() => OwnerGuard.EnsureAnotherOwner(null!, Guid.NewGuid()));
        _ = Assert.Throws<ArgumentNullException>(() => TaxIdentifier.Normalize("1", null!));
        _ = Assert.Throws<ArgumentNullException>(() => TaxIdentifier.FormatUid(null!));
        _ = Assert.Throws<ArgumentNullException>(() => TaxIdentifier.FindTenant(null!, "1", "IT"));
        _ = Assert.Throws<ArgumentNullException>(() => TaxIdentifier.FindTenant([], null!, "IT"));
        _ = Assert.Throws<ArgumentNullException>(() => TaxIdentifier.FindTenant([], "1", null!));
    }

    [Fact]
    public void OwnerGuard_NeedsAnotherActiveOwner()
    {
        var tenant = Guid.NewGuid();
        var leaving = Guid.NewGuid();
        var other = new TenantMembership(tenant, Guid.NewGuid(), TenantRoles.Owner);
        var suspended = new TenantMembership(tenant, Guid.NewGuid(), TenantRoles.Owner);
        suspended.Suspend(DateTime.UtcNow);
        var member = new TenantMembership(tenant, Guid.NewGuid(), TenantRoles.Member);
        var self = new TenantMembership(tenant, leaving, TenantRoles.Owner);

        OwnerGuard.EnsureAnotherOwner([self, other], leaving);
        var alone = Assert.Throws<ConflictException>(() => OwnerGuard.EnsureAnotherOwner([self, suspended, member], leaving));

        Assert.Equal(AdminErrors.LastOwner, alone.Code);
    }

    [Theory]
    [InlineData("IT01234567890", "IT", "01234567890")]
    [InlineData("012 3456.7890", "IT", "01234567890")]
    [InlineData("123", "IT", null)]
    [InlineData("CHE-116.281.710 MWST", "CH", "CHE116281710")]
    [InlineData("CHE116281710", "CH", "CHE116281710")]
    [InlineData("116281710", "CH", null)]
    [InlineData("DE123456789", "DE", "123456789")]
    [InlineData("12345678", "DE", null)]
    [InlineData("FRAB123456789", "FR", "AB123456789")]
    [InlineData("ESX1234567Z", "ES", "X1234567Z")]
    [InlineData("123456789", "US", "123456789")]
    [InlineData("12-3456789", "US", "123456789")]
    [InlineData("whatever", "BR", null)]
    [InlineData(null, "IT", null)]
    public void Normalize_CanonicalizesPerCountry(string? value, string country, string? expected) =>
        Assert.Equal(expected, TaxIdentifier.Normalize(value, country));

    [Fact]
    public void FormatUid_GroupsTheDigits() =>
        Assert.Equal("CHE-116.281.710", TaxIdentifier.FormatUid("CHE116281710"));

    [Fact]
    public void FindTenant_MatchesTheCanonicalIdentifier()
    {
        var italian = new Tenant("IT", "IT");
        italian.SetFiscalIdentifiers(fiscalCode: null, vatNumber: "IT 01234567890", uidNumber: null);
        var swiss = new Tenant("CH", "CH", "CH", "CHF");
        swiss.SetFiscalIdentifiers(fiscalCode: null, vatNumber: null, uidNumber: "CHE-116.281.710");
        var german = new Tenant("DE", "DE", "DE", "EUR");
        german.SetFiscalIdentifiers(fiscalCode: null, vatNumber: "DE123456789", uidNumber: null);
        Tenant[] all = [italian, swiss, german];

        Assert.Same(italian, TaxIdentifier.FindTenant(all, "01234567890", "IT"));
        Assert.Same(swiss, TaxIdentifier.FindTenant(all, "CHE116281710", "CH"));
        Assert.Same(german, TaxIdentifier.FindTenant(all, "123456789", "DE"));
        Assert.Null(TaxIdentifier.FindTenant(all, "99999999999", "IT"));
        Assert.Null(TaxIdentifier.FindTenant(all, "123456789", "FR"));
    }
}

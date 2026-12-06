// <copyright file="ModuleAccessGateTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Platform.Access;
using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.Platform;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Platform.Access;

public sealed class ModuleAccessGateTests
{
    private static readonly ModulePermission SalesRead = new("sales", ModuleAccessLevel.Read, [TenantRoles.Admin, TenantRoles.Owner], ["reports.view"]);

    [Fact]
    public void Evaluate_NullArguments_Throw()
    {
        Assert.Throws<ArgumentNullException>(() => ModuleAccessGate.Evaluate(null!, [], SalesRead));
        Assert.Throws<ArgumentNullException>(() => ModuleAccessGate.Evaluate("admin", null!, SalesRead));
        Assert.Throws<ArgumentNullException>(() => ModuleAccessGate.Evaluate("admin", [], null!));
    }

    [Fact]
    public void Evaluate_AllowedRole_IsGranted() =>
        Assert.True(ModuleAccessGate.Evaluate(TenantRoles.Admin, [], SalesRead));

    [Fact]
    public void Evaluate_OtherRoleWithoutPermissions_IsDenied() =>
        Assert.False(ModuleAccessGate.Evaluate(TenantRoles.Member, [], SalesRead));

    [Fact]
    public void Evaluate_WildcardRule_GrantsEveryRole() =>
        Assert.True(ModuleAccessGate.Evaluate(TenantRoles.Member, [], new ModulePermission("sales", ModuleAccessLevel.Read, [TenantRoles.Wildcard])));

    [Fact]
    public void Evaluate_ExplicitModulePermission_IsGranted() =>
        Assert.True(ModuleAccessGate.Evaluate(TenantRoles.Member, ["sales.read"], SalesRead));

    [Fact]
    public void Evaluate_WritePermission_UsesWriteSuffix()
    {
        var rule = new ModulePermission("sales", ModuleAccessLevel.Write, [TenantRoles.Owner]);

        Assert.True(ModuleAccessGate.Evaluate(TenantRoles.Member, ["sales.write"], rule));
        Assert.False(ModuleAccessGate.Evaluate(TenantRoles.Member, ["sales.read"], rule));
    }

    [Fact]
    public void Evaluate_WildcardPermission_IsGranted() =>
        Assert.True(ModuleAccessGate.Evaluate(TenantRoles.Member, [TenantRoles.Wildcard], SalesRead));

    [Fact]
    public void Evaluate_RuleGrant_IsGranted() =>
        Assert.True(ModuleAccessGate.Evaluate(TenantRoles.Member, ["reports.view"], SalesRead));

    [Theory]
    [InlineData("deny:sales")]
    [InlineData("deny:sales.read")]
    public void Evaluate_DenyToken_OverridesRoleForNonOwners(string deny) =>
        Assert.False(ModuleAccessGate.Evaluate(TenantRoles.Admin, [deny, "sales.read"], SalesRead));

    [Fact]
    public void Evaluate_DenyTokenForOtherAccess_IsIgnored() =>
        Assert.True(ModuleAccessGate.Evaluate(TenantRoles.Admin, ["deny:sales.write"], SalesRead));

    [Fact]
    public void Evaluate_Owner_IgnoresDenyTokens() =>
        Assert.True(ModuleAccessGate.Evaluate(TenantRoles.Owner, ["deny:sales"], SalesRead));

    [Fact]
    public async Task AllowsAsync_BlankModule_Throws()
    {
        var gate = CreateGate([], []);

        await Assert.ThrowsAsync<ArgumentException>(() => gate.AllowsAsync(Guid.NewGuid(), Guid.NewGuid(), " ", ModuleAccessLevel.Read));
        await Assert.ThrowsAsync<ArgumentNullException>(() => gate.AllowsAsync(Guid.NewGuid(), Guid.NewGuid(), null!, ModuleAccessLevel.Read));
    }

    [Fact]
    public async Task AllowsAsync_UnknownModule_Throws()
    {
        var gate = CreateGate([SalesRead], []);

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => gate.AllowsAsync(Guid.NewGuid(), Guid.NewGuid(), "sales", ModuleAccessLevel.Write));

        Assert.Contains("[sales]", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task AllowsAsync_MissingUserOrTenant_IsDenied()
    {
        var gate = CreateGate([SalesRead], []);

        Assert.False(await gate.AllowsAsync(userId: null, Guid.NewGuid(), "sales", ModuleAccessLevel.Read));
        Assert.False(await gate.AllowsAsync(Guid.NewGuid(), tenantId: null, "sales", ModuleAccessLevel.Read));
    }

    [Fact]
    public async Task AllowsAsync_NoMembership_IsDenied()
    {
        var gate = CreateGate([SalesRead], [new TenantMembership(Guid.NewGuid(), Guid.NewGuid(), TenantRoles.Admin)]);

        Assert.False(await gate.AllowsAsync(Guid.NewGuid(), Guid.NewGuid(), "sales", ModuleAccessLevel.Read));
    }

    [Fact]
    public async Task AllowsAsync_SuspendedMembership_IsDenied()
    {
        var membership = new TenantMembership(Guid.NewGuid(), Guid.NewGuid(), TenantRoles.Admin);
        membership.Suspend(DateTime.UtcNow);
        var gate = CreateGate([SalesRead], [membership]);

        Assert.False(await gate.AllowsAsync(membership.UserId, membership.TenantId, "sales", ModuleAccessLevel.Read));
    }

    [Fact]
    public async Task AllowsAsync_ActiveMembership_EvaluatesRuleWithNormalizedModule()
    {
        var admin = new TenantMembership(Guid.NewGuid(), Guid.NewGuid(), TenantRoles.Admin);
        var member = new TenantMembership(admin.TenantId, Guid.NewGuid(), TenantRoles.Member);
        var gate = CreateGate([SalesRead], [admin, member]);

        Assert.True(await gate.AllowsAsync(admin.UserId, admin.TenantId, "  SALES ", ModuleAccessLevel.Read));
        Assert.False(await gate.AllowsAsync(member.UserId, member.TenantId, "sales", ModuleAccessLevel.Read));
    }

    private static ModuleAccessGate CreateGate(ModulePermission[] permissions, TenantMembership[] memberships) =>
        new(new InMemoryRepository<ModulePermission>(permissions), new InMemoryRepository<TenantMembership>(memberships));
}

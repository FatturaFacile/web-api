// <copyright file="AdminListingHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Platform.Admin;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Platform.Admin;

public sealed class AdminListingHandlerTests
{
    private readonly AdminHarness _harness = new();

    [Fact]
    public async Task AccessOptions_ListRolesModulesAndLevels()
    {
        var handler = new GetAccessOptionsQueryHandler(_harness.Modules);

        var options = await handler.Handle(new GetAccessOptionsQuery(), CancellationToken.None);

        Assert.Equal(AdminAccessCatalog.Roles, options.Roles);
        Assert.Equal(["crm", "sales"], options.Modules);
        Assert.Equal(AdminAccessCatalog.Levels, options.Levels);
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Users_DelegateToTheDirectoryWithDefaults()
    {
        var page = new GridPagedResult<AdminUserDto>([new AdminUserDto { Name = "Ada" }], 1, 1, 25);
        _ = _harness.Directory.Setup(d => d.SearchUsersAsync("ada", 1, 25, It.IsAny<CancellationToken>())).ReturnsAsync(page);
        var handler = new ListAdminUsersQueryHandler(_harness.Directory.Object);

        var result = await handler.Handle(new ListAdminUsersQuery("  ada ", null, null), CancellationToken.None);

        Assert.Same(page, result);
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Users_WithoutSearchAndWithPaging_PassNullAndTheRequestedPage()
    {
        var page = new GridPagedResult<AdminUserDto>([], 0, 3, 10);
        _ = _harness.Directory.Setup(d => d.SearchUsersAsync(null, 3, 10, It.IsAny<CancellationToken>())).ReturnsAsync(page);
        var handler = new ListAdminUsersQueryHandler(_harness.Directory.Object);

        var result = await handler.Handle(new ListAdminUsersQuery("   ", 3, 10), CancellationToken.None);

        Assert.Same(page, result);
    }

    [Fact]
    public async Task Tenants_AreOrderedByNameAndFilteredBySearch()
    {
        _ = _harness.AddTenant("Zeta");
        _ = _harness.AddTenant("Alpha");
        _ = _harness.AddTenant("Alphabet");
        var handler = new ListAdminTenantsQueryHandler(_harness.Tenants, new GridQuery(new FakeQueryExecutor()));

        var all = await handler.Handle(new ListAdminTenantsQuery(null, null, null), CancellationToken.None);
        var filtered = await handler.Handle(new ListAdminTenantsQuery(" Alpha", 1, 1), CancellationToken.None);
        var second = await handler.Handle(new ListAdminTenantsQuery("Alpha", 2, 1), CancellationToken.None);

        Assert.Equal(["Alpha", "Alphabet", "Zeta"], all.Items.Select(t => t.Name));
        Assert.Equal(50, all.PerPage);
        Assert.Equal(2, filtered.Total);
        Assert.Equal(["Alpha"], filtered.Items.Select(t => t.Name));
        Assert.Equal(["Alphabet"], second.Items.Select(t => t.Name));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task UserTenants_ListTheMembershipsWithTheirLevels()
    {
        var user = _harness.AddAccount();
        var zeta = _harness.AddTenant("Zeta");
        var alpha = _harness.AddTenant("Alpha");
        _ = _harness.AddMembership(zeta.Id, user.Id, TenantRoles.Admin, false, "crm.write", "crm.read");
        _ = _harness.AddMembership(alpha.Id, user.Id, TenantRoles.Member, true, "deny:sales");
        _ = _harness.AddMembership(Guid.NewGuid(), user.Id);
        var handler = new ListUserTenantAccessQueryHandler(_harness.Directory.Object, _harness.Reader());

        var access = await handler.Handle(new ListUserTenantAccessQuery(user.Id), CancellationToken.None);

        Assert.Equal(["Alpha", "Zeta"], access.Select(a => a.TenantName));
        Assert.True(access[0].Suspended);
        Assert.Equal("blocked", access[0].Modules["sales"]);
        Assert.Equal("write", access[1].Modules["crm"]);
        Assert.Equal(TenantRoles.Admin, access[1].Role);
        Assert.Equal(["crm.write", "crm.read"], access[1].Permissions);
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task UserTenants_OfAUserWithoutMembershipAreEmpty()
    {
        var user = _harness.AddAccount();
        var handler = new ListUserTenantAccessQueryHandler(_harness.Directory.Object, _harness.Reader());

        Assert.Empty(await handler.Handle(new ListUserTenantAccessQuery(user.Id), CancellationToken.None));
    }

    [Fact]
    public async Task UserTenants_OfAnUnknownUser_AreNotFound()
    {
        var handler = new ListUserTenantAccessQueryHandler(_harness.Directory.Object, _harness.Reader());

        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new ListUserTenantAccessQuery(Guid.NewGuid()), CancellationToken.None));

        Assert.Equal(AdminErrors.UserNotFound, error.Code);
    }

    [Fact]
    public async Task Reader_SkipsMembershipsOfUnknownTenants()
    {
        var user = _harness.AddAccount();
        _ = _harness.AddMembership(Guid.NewGuid(), user.Id);

        Assert.Empty(await _harness.Reader().TenantsOfAsync(user.Id, CancellationToken.None));
    }

    [Fact]
    public void Validators_BoundTheSearchAndThePaging()
    {
        var users = new ListAdminUsersQueryValidator();
        var tenants = new ListAdminTenantsQueryValidator();

        Assert.True(users.Validate(new ListAdminUsersQuery(null, null, null)).IsValid);
        Assert.True(users.Validate(new ListAdminUsersQuery(new string('a', 100), 1, 100)).IsValid);
        Assert.False(users.Validate(new ListAdminUsersQuery(new string('a', 101), null, null)).IsValid);
        Assert.False(users.Validate(new ListAdminUsersQuery(null, null, 0)).IsValid);
        Assert.False(users.Validate(new ListAdminUsersQuery(null, null, 101)).IsValid);
        Assert.True(tenants.Validate(new ListAdminTenantsQuery(null, null, null)).IsValid);
        Assert.False(tenants.Validate(new ListAdminTenantsQuery(new string('a', 101), null, null)).IsValid);
        Assert.False(tenants.Validate(new ListAdminTenantsQuery(null, null, 101)).IsValid);
        Assert.Equal("per_page", tenants.Validate(new ListAdminTenantsQuery(null, null, 0)).Errors[0].PropertyName);
    }
}

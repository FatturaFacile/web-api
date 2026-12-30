// <copyright file="ScimUserDirectoryTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Iam.Scim;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Infrastructure.Iam.Scim;
using FatturaFacile.Infrastructure.Identity;
using FatturaFacile.Infrastructure.Persistence;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Iam;

/// <summary>
/// The directory an identity provider manages through SCIM: provisioning, renaming, suspension and the protected owner.
/// </summary>
/// <param name="factory">The API.</param>
public sealed class ScimUserDirectoryTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Members_AreProvisionedListedAndFound()
    {
        await using var scope = factory.Services.CreateAsyncScope();
        using var global = scope.ServiceProvider.GetRequiredService<ITenantProvider>().BeginGlobalScope();
        var (directory, context) = Resolve(scope.ServiceProvider);
        var tenant = await TenantAsync(context);
        var mail = Unique("list");

        var created = await directory.CreateAsync(tenant, new ScimUserDraft($" {mail} ", mail, "  Ada  "), default);
        var suspended = await directory.CreateAsync(tenant, new ScimUserDraft(Unique("off"), null, " ", Active: false, Role: "admin"), default);
        _ = await context.SaveChangesAsync();

        Assert.NotNull(created);
        Assert.Equal((mail, "Ada", true, ProvisionableRoles.Default), (created.UserName, created.DisplayName, created.Active, created.Role));
        Assert.NotNull(suspended);
        Assert.Equal((suspended.Email, false, "admin"), (suspended.DisplayName, suspended.Active, suspended.Role));
        Assert.Null(await directory.CreateAsync(tenant, new ScimUserDraft(mail, mail, null), default));

        var all = await directory.ListAsync(tenant, " ", 1, 10, default);
        var filtered = await directory.ListAsync(tenant, mail.ToUpperInvariant(), 1, 10, default);

        Assert.Equal((2, 1), (all.Total, all.StartIndex));
        Assert.Equal(created.Id, Assert.Single(filtered.Items).Id);
        Assert.Equal("Ada", (await directory.FindAsync(tenant, created.Id, default))?.DisplayName);
        Assert.Null(await directory.FindAsync(tenant, Guid.NewGuid(), default));
        Assert.Equal(suspended.Id, Assert.Single(await directory.ListByRoleAsync(tenant, "admin", default)).Id);
    }

    [Fact]
    public async Task AnAccountOfAnotherTenant_IsAdded_ButNeverRenamed()
    {
        await using var scope = factory.Services.CreateAsyncScope();
        using var global = scope.ServiceProvider.GetRequiredService<ITenantProvider>().BeginGlobalScope();
        var (directory, context) = Resolve(scope.ServiceProvider);
        var first = await TenantAsync(context);
        var second = await TenantAsync(context);
        var mail = Unique("shared");
        var created = await directory.CreateAsync(first, new ScimUserDraft(mail, mail, "Shared"), default);
        _ = await context.SaveChangesAsync();

        var added = await directory.CreateAsync(second, new ScimUserDraft(mail, mail, "Ignored"), default);
        _ = await context.SaveChangesAsync();
        var replaced = await directory.ReplaceAsync(second, created!.Id, new ScimUserDraft(Unique("new"), null, "Renamed"), default);
        _ = await context.SaveChangesAsync();

        Assert.Equal(created.Id, added!.Id);
        Assert.Equal((mail, "Shared"), (replaced!.UserName, replaced.DisplayName));
    }

    [Fact]
    public async Task Replace_RenamesSuspendsReactivatesAndChangesTheRole()
    {
        await using var scope = factory.Services.CreateAsyncScope();
        using var global = scope.ServiceProvider.GetRequiredService<ITenantProvider>().BeginGlobalScope();
        var (directory, context) = Resolve(scope.ServiceProvider);
        var tenant = await TenantAsync(context);
        var mail = Unique("rename");
        var other = Unique("taken");
        var created = await directory.CreateAsync(tenant, new ScimUserDraft(mail, mail, "Old"), default);
        _ = await directory.CreateAsync(tenant, new ScimUserDraft(other, other, "Other"), default);
        _ = await context.SaveChangesAsync();
        var id = created!.Id;

        var sameAddress = await directory.ReplaceAsync(tenant, id, new ScimUserDraft(mail.ToUpperInvariant(), null, "New", Active: false), default);
        _ = await context.SaveChangesAsync();
        var stillSuspended = await directory.ReplaceAsync(tenant, id, new ScimUserDraft(mail, null, "New", Active: false), default);
        _ = await context.SaveChangesAsync();
        var moved = Unique("moved");
        var reactivated = await directory.ReplaceAsync(tenant, id, new ScimUserDraft(moved, null, null, Active: true, Role: "admin"), default);
        _ = await context.SaveChangesAsync();
        var clash = await Assert.ThrowsAsync<ConflictException>(() => directory.ReplaceAsync(tenant, id, new ScimUserDraft(other, null, null), default));

        Assert.Equal((mail, "New", false), (sameAddress!.UserName, sameAddress.DisplayName, sameAddress.Active));
        Assert.False(stillSuspended!.Active);
        Assert.Equal((moved, moved, true, "admin"), (reactivated!.UserName, reactivated.DisplayName, reactivated.Active, reactivated.Role));
        Assert.Equal("scim_unique", clash.Code);
        Assert.Null(await directory.ReplaceAsync(tenant, Guid.NewGuid(), new ScimUserDraft(mail, null, null), default));
    }

    [Fact]
    public async Task RolesAndRemoval_NeverTouchTheOwner()
    {
        await using var scope = factory.Services.CreateAsyncScope();
        using var global = scope.ServiceProvider.GetRequiredService<ITenantProvider>().BeginGlobalScope();
        var (directory, context) = Resolve(scope.ServiceProvider);
        var tenant = await TenantAsync(context);
        var elsewhere = await TenantAsync(context);
        var owner = await directory.CreateAsync(tenant, new ScimUserDraft(Unique("owner"), null, null, Role: TenantRoles.Owner), default);
        var member = await directory.CreateAsync(tenant, new ScimUserDraft(Unique("member"), null, null), default);
        var traveller = await directory.CreateAsync(elsewhere, new ScimUserDraft(Unique("traveller"), null, null), default);
        _ = await context.SaveChangesAsync();
        _ = await directory.CreateAsync(tenant, new ScimUserDraft(traveller!.UserName, null, null), default);
        _ = await context.SaveChangesAsync();

        Assert.True(await directory.SetRoleAsync(tenant, member!.Id, "admin", default));
        Assert.False(await directory.SetRoleAsync(tenant, Guid.NewGuid(), "admin", default));
        var role = await Assert.ThrowsAsync<ForbiddenAccessException>(() => directory.SetRoleAsync(tenant, owner!.Id, "admin", default));
        _ = await Assert.ThrowsAsync<ForbiddenAccessException>(() => directory.RemoveAsync(tenant, owner!.Id, default));
        _ = await Assert.ThrowsAsync<ForbiddenAccessException>(() => directory.ReplaceAsync(tenant, owner!.Id, new ScimUserDraft(owner.UserName, null, null), default));
        Assert.Equal(ScimUserDirectory.OwnerProtectedCode, role.Code);

        Assert.True(await directory.RemoveAsync(tenant, member.Id, default));
        Assert.True(await directory.RemoveAsync(tenant, traveller.Id, default));
        _ = await context.SaveChangesAsync();

        Assert.False(await directory.RemoveAsync(tenant, member.Id, default));
        Assert.Null((await context.Users.FindAsync(member.Id))!.ActiveTenantId);
        Assert.Equal(elsewhere, (await context.Users.FindAsync(traveller.Id))!.ActiveTenantId);
    }

    [Fact]
    public async Task AnAddressIdentityRefuses_IsAValidationError_AndArgumentsAreRequired()
    {
        await using var scope = factory.Services.CreateAsyncScope();
        using var global = scope.ServiceProvider.GetRequiredService<ITenantProvider>().BeginGlobalScope();
        var (directory, context) = Resolve(scope.ServiceProvider);
        var tenant = await TenantAsync(context);

        _ = await Assert.ThrowsAsync<RequestValidationException>(() => directory.CreateAsync(tenant, new ScimUserDraft("not an address@scim.test", null, null), default));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => directory.CreateAsync(tenant, null!, default));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => directory.ReplaceAsync(tenant, Guid.NewGuid(), null!, default));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => directory.SetRoleAsync(tenant, Guid.NewGuid(), null!, default));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => directory.ListByRoleAsync(tenant, null!, default));
    }

    private static (ScimUserDirectory Directory, ApplicationDbContext Context) Resolve(IServiceProvider services)
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        var directory = new ScimUserDirectory(context, services.GetRequiredService<UserManager<ApplicationUser>>(), services.GetRequiredService<IDateTimeProvider>());
        return (directory, context);
    }

    private static string Unique(string name) => $"{name}-{Guid.NewGuid():N}@scim.test";

    private static async Task<Guid> TenantAsync(ApplicationDbContext context)
    {
        var tenant = new Tenant("Scim", "Scim Ltd");
        _ = context.Add(tenant);
        _ = await context.SaveChangesAsync();
        return tenant.Id;
    }
}

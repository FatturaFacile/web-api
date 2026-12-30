// <copyright file="IdentityAndTenancyTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Claims;
using FatturaFacile.Application.Platform.Access;
using FatturaFacile.Infrastructure.Identity;
using FatturaFacile.Infrastructure.Persistence.Conventions;
using FatturaFacile.Infrastructure.Tenancy;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace FatturaFacile.IntegrationTests.Persistence;

public sealed class IdentityAndTenancyTests
{
    [Fact]
    public async Task UserDirectory_FindsUsersAndStoresThePreferredTenant()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        var userId = Guid.Empty;
        var tenantId = Guid.Empty;
        await db.InGlobalScopeAsync(async ctx =>
        {
            tenantId = (await TestData.AddTenantAsync(ctx)).Id;
            userId = (await TestData.AddUserAsync(ctx, "dir@test.local")).Id;
        });

        await using var scope = db.CreateScope();
        var directory = scope.ServiceProvider.GetRequiredService<IUserDirectory>();
        var context = scope.ServiceProvider.GetRequiredService<Infrastructure.Persistence.ApplicationDbContext>();

        var found = await directory.FindAsync(userId, CancellationToken.None);
        await directory.SetPreferredTenantAsync(userId, tenantId, CancellationToken.None);
        await directory.SetPreferredTenantAsync(Guid.CreateVersion7(), tenantId, CancellationToken.None);
        await context.SaveChangesAsync();

        Assert.Equal("dir@test.local", found!.Email);
        Assert.Null(await directory.FindAsync(Guid.CreateVersion7(), CancellationToken.None));
        Assert.Equal(tenantId, (await directory.FindAsync(userId, CancellationToken.None))!.PreferredTenantId);
    }

    [Fact]
    public async Task ClaimsFactory_AddsTheFatturaFacileClaims()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        await using var scope = db.CreateScope();
        var user = new ApplicationUser { Id = Guid.CreateVersion7(), UserName = "claims@test.local", Name = "Claims", Locale = "de", IsPlatformAdmin = true, IsActive = false };
        var userManager = new Mock<UserManager<ApplicationUser>>(Mock.Of<IUserStore<ApplicationUser>>(), null!, null!, null!, null!, null!, null!, null!, null!);
        userManager.Setup(m => m.GetUserIdAsync(user)).ReturnsAsync(user.Id.ToString());
        userManager.Setup(m => m.GetUserNameAsync(user)).ReturnsAsync(user.UserName);
        var sessionId = Guid.CreateVersion7();
        var sessions = new Mock<Application.Iam.Sessions.IUserSessionRegistry>();
        sessions.Setup(r => r.OpenAsync(user.Id, It.IsAny<Guid?>(), It.IsAny<CancellationToken>())).ReturnsAsync(sessionId);
        var factory = new ApplicationUserClaimsPrincipalFactory(userManager.Object, Options.Create(new IdentityOptions()), sessions.Object);

        var principal = await factory.CreateAsync(user);

        Assert.Equal("true", principal.FindFirstValue(FatturaFacileClaimTypes.IsPlatformAdmin));
        Assert.Equal("false", principal.FindFirstValue(FatturaFacileClaimTypes.IsActive));
        Assert.Equal("de", principal.FindFirstValue(FatturaFacileClaimTypes.Locale));
        Assert.Equal("Claims", principal.FindFirstValue(FatturaFacileClaimTypes.DisplayName));
        Assert.Equal(sessionId.ToString(), principal.FindFirstValue(FatturaFacileClaimTypes.SessionId));
        await Assert.ThrowsAsync<ArgumentNullException>(() => factory.CreateAsync(null!));
    }

    [Fact]
    public async Task ActiveUserConfirmation_AcceptsOnlyActiveUndeletedUsers()
    {
        var confirmation = new ActiveUserConfirmation();
        var deleted = new ApplicationUser();
        deleted.MarkDeleted(DateTime.UtcNow, by: null);

        Assert.True(await confirmation.IsConfirmedAsync(null!, new ApplicationUser()));
        Assert.False(await confirmation.IsConfirmedAsync(null!, new ApplicationUser { IsActive = false }));
        Assert.False(await confirmation.IsConfirmedAsync(null!, deleted));
        await Assert.ThrowsAsync<ArgumentNullException>(() => confirmation.IsConfirmedAsync(null!, null!));
    }

    [Fact]
    public void ApplicationUser_ManagesIdentityAuditAndDeletion()
    {
        var user = new ApplicationUser();
        var at = DateTime.UtcNow;
        var by = Guid.CreateVersion7();

        user.EnsureIdentity();
        user.StampCreated(at, by);
        user.StampUpdated(at, by);
        user.MarkDeleted(at, by);
        var deleted = user.IsDeleted;
        user.Restore();

        Assert.NotEqual(Guid.Empty, user.Id);
        Assert.Equal(by, user.CreatedBy);
        Assert.Equal(by, user.UpdatedBy);
        Assert.True(deleted);
        Assert.False(user.IsDeleted);
        Assert.Null(user.DeletedBy);
    }

    [Fact]
    public void TenantProvider_TracksTenantAndNestedGlobalScopes()
    {
        var provider = new TenantProvider();
        provider.SetTenant(Guid.CreateVersion7());

        var outer = provider.BeginGlobalScope();
        var inner = provider.BeginGlobalScope();
        inner.Dispose();
        inner.Dispose();
        var stillGlobal = provider.IsGlobalScope;
        outer.Dispose();

        Assert.True(provider.HasTenant);
        Assert.True(stillGlobal);
        Assert.False(provider.IsGlobalScope);
    }

    [Fact]
    public void CompanyBranchProvider_StoresTheScopes()
    {
        var provider = new CompanyBranchProvider();
        var company = Guid.CreateVersion7();
        var scope = new BranchScope([company], [company], company);

        provider.SetCompanyScope(company, [company]);
        provider.SetBranchScope(scope);

        Assert.Equal(company, provider.ActiveCompanyId);
        Assert.Equal([company], provider.AllowedCompanyIds);
        Assert.Same(scope, provider.Branches);
        Assert.Throws<ArgumentNullException>(() => provider.SetBranchScope(null!));
    }

    [Fact]
    public void SystemServices_DescribeTheSystemActorAndClock()
    {
        var user = new SystemCurrentUserService();
        var clock = new SystemDateTimeProvider(TimeProvider.System);

        Assert.Null(user.UserId);
        Assert.False(user.IsAuthenticated);
        Assert.Null(user.Email);
        Assert.False(user.IsPlatformAdmin);
        Assert.Null(user.Locale);
        Assert.Equal(DateTimeKind.Utc, clock.UtcNow.Kind);
    }

    [Fact]
    public void Conventions_NormalizeDatesAndNames()
    {
        var local = new DateTime(2026, 1, 1, 12, 0, 0, DateTimeKind.Local);
        var unspecified = new DateTime(2026, 1, 1, 12, 0, 0, DateTimeKind.Unspecified);
        var utc = new DateTime(2026, 1, 1, 12, 0, 0, DateTimeKind.Utc);

        Assert.Equal(local.ToUniversalTime(), UtcDateTimeConverter.ToUtc(local));
        Assert.Equal(DateTimeKind.Utc, UtcDateTimeConverter.ToUtc(unspecified).Kind);
        Assert.Equal(utc, UtcDateTimeConverter.ToUtc(utc));
        // Since .NET 11 a DateTime with an unknown kind cannot even be built, so the converter never sees one
        Assert.Throws<ArgumentException>(() => UtcDateTimeConverter.ToUtc(DateTime.SpecifyKind(utc, (DateTimeKind)42)));
        Assert.Equal("active_tenant_id", NamingConventions.ToSnakeCase("ActiveTenantId"));
        Assert.Equal("permissions", NamingConventions.ToSnakeCase("_permissions"));
        Assert.Throws<ArgumentException>(() => NamingConventions.ToSnakeCase(" "));
        Assert.Throws<ArgumentNullException>(() => NamingConventions.ApplySnakeCaseColumns(null!));
    }

    [Fact]
    public void JsonColumnConversions_RoundTripListsAndDictionaries()
    {
        var list = JsonColumnConversions.StringListConverter;
        var dictionary = JsonColumnConversions.StringDictionaryConverter;

        var listJson = (string)list.ConvertToProvider(new List<string> { "a", "b" })!;
        var dictJson = (string)dictionary.ConvertToProvider(new Dictionary<string, string>(StringComparer.Ordinal) { ["K"] = "v" })!;

        Assert.Equal(["a", "b"], (List<string>)list.ConvertFromProvider(listJson)!);
        Assert.Empty((List<string>)list.ConvertFromProvider(" ")!);
        Assert.Empty((List<string>)list.ConvertFromProvider("null")!);
        Assert.Equal("v", ((Dictionary<string, string>)dictionary.ConvertFromProvider(dictJson)!)["k"]);
        Assert.Empty((Dictionary<string, string>)dictionary.ConvertFromProvider(string.Empty)!);
        Assert.Empty((Dictionary<string, string>)dictionary.ConvertFromProvider("null")!);
        Assert.True(JsonColumnConversions.StringListComparer.Equals(["a"], ["a"]));
        Assert.Equal(JsonColumnConversions.StringListComparer.GetHashCode(["a"]), JsonColumnConversions.StringListComparer.GetHashCode(["a"]));
        Assert.NotNull(JsonColumnConversions.StringListComparer.Snapshot(["a"]));
        var map = new Dictionary<string, string>(StringComparer.Ordinal) { ["a"] = "1" };
        Assert.True(JsonColumnConversions.StringDictionaryComparer.Equals(map, new Dictionary<string, string>(map, StringComparer.Ordinal)));
        Assert.Equal(JsonColumnConversions.StringDictionaryComparer.GetHashCode(map), JsonColumnConversions.StringDictionaryComparer.GetHashCode(new Dictionary<string, string>(map, StringComparer.Ordinal)));
        Assert.NotNull(JsonColumnConversions.StringDictionaryComparer.Snapshot(map));
    }
}

// <copyright file="AccountGatewaysTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Iam.Factors;
using FatturaFacile.Application.Iam.Invitations;
using FatturaFacile.Application.Iam.Sso;
using FatturaFacile.Application.Iam.TwoFactor;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Infrastructure.Identity;
using FatturaFacile.Infrastructure.Persistence;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Iam;

/// <summary>
/// The gateways over the account store: passwords, one-time codes, invitations, second factors and single sign-on.
/// </summary>
/// <param name="factory">The API.</param>
public sealed class AccountGatewaysTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Password = "Correct-horse-9-battery!";

    private const string NewPassword = "Another-horse-8-battery?";

    [Fact]
    public async Task Passwords_AreCheckedRememberedAndReplaced()
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var services = scope.ServiceProvider;
        using var global = services.GetRequiredService<ITenantProvider>().BeginGlobalScope();
        var users = services.GetRequiredService<UserManager<ApplicationUser>>();
        var accounts = services.GetRequiredService<IAccountGateway>();
        var user = await AddAsync(users, Password);
        var passwordless = await AddAsync(users, password: null);
        var nobody = Guid.NewGuid();

        Assert.Equal(user.Id, (await accounts.FindByEmailAsync(user.Email!, default))?.Id);
        Assert.Null(await accounts.FindByEmailAsync("nobody@gateway.test", default));
        Assert.Equal(user.Email, (await accounts.FindByIdAsync(user.Id, default))?.Email);
        Assert.Null(await accounts.FindByIdAsync(nobody, default));
        Assert.True(await accounts.CheckPasswordAsync(user.Id, Password, default));
        Assert.False(await accounts.CheckPasswordAsync(nobody, Password, default));
        Assert.True(await accounts.WasUsedBeforeAsync(user.Id, Password, 0, default));
        Assert.False(await accounts.WasUsedBeforeAsync(user.Id, NewPassword, 0, default));
        Assert.False(await accounts.WasUsedBeforeAsync(passwordless.Id, Password, 3, default));
        Assert.False(await accounts.WasUsedBeforeAsync(nobody, Password, 3, default));

        Assert.False((await accounts.SetPasswordAsync(nobody, NewPassword, viaReset: false, 3, default)).Succeeded);
        Assert.NotEmpty((await accounts.SetPasswordAsync(user.Id, "short", viaReset: false, 3, default)).Errors);
        Assert.True((await accounts.SetPasswordAsync(user.Id, NewPassword, viaReset: true, 3, default)).Succeeded);
        Assert.True((await accounts.SetPasswordAsync(passwordless.Id, NewPassword, viaReset: false, 3, default)).Succeeded);
        Assert.True(await accounts.WasUsedBeforeAsync(user.Id, Password, 3, default));
        Assert.False(await accounts.WasUsedBeforeAsync(user.Id, Password, 0, default));

        await accounts.ConfirmEmailAsync(user.Id, default);
        await accounts.ConfirmEmailAsync(nobody, default);
        Assert.True((await accounts.FindByIdAsync(user.Id, default))?.EmailConfirmed);

        user.MarkDeleted(DateTime.UtcNow, by: null);
        _ = await users.UpdateAsync(user);
        Assert.Null(await accounts.FindByEmailAsync(user.Email!, default));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => accounts.FindByEmailAsync(null!, default));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => accounts.CheckPasswordAsync(user.Id, null!, default));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => accounts.WasUsedBeforeAsync(user.Id, null!, 1, default));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => accounts.SetPasswordAsync(user.Id, null!, viaReset: false, 1, default));
    }

    [Fact]
    public async Task OneTimeCodes_AreSetUpConfirmedRedeemedAndRemoved()
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var services = scope.ServiceProvider;
        using var global = services.GetRequiredService<ITenantProvider>().BeginGlobalScope();
        var gateway = services.GetRequiredService<ITwoFactorGateway>();
        var user = await AddAsync(services.GetRequiredService<UserManager<ApplicationUser>>(), Password);

        var before = await gateway.GetStateAsync(user.Id, default);
        var setup = await gateway.BeginTotpSetupAsync(user.Id, default);
        var pending = await gateway.GetStateAsync(user.Id, default);

        Assert.Equal((false, false), (before.Enabled, before.SetupPending));
        Assert.Contains("secret=" + setup.Secret, setup.OtpAuthUri, StringComparison.Ordinal);
        Assert.True(pending.SetupPending);
        Assert.Null(await gateway.ConfirmTotpAsync(user.Id, TotpCodes.Wrong(setup.Secret), default));

        var code = TotpCodes.Current(setup.Secret);
        var recovery = await gateway.ConfirmTotpAsync(user.Id, code[..3] + " - " + code[3..], default);

        Assert.NotNull(recovery);
        Assert.Equal(10, recovery.Count);
        var enabled = await gateway.GetStateAsync(user.Id, default);
        Assert.Equal((true, false, 10), (enabled.Enabled, enabled.SetupPending, enabled.RecoveryCodesRemaining));
        Assert.True(await gateway.VerifyAsync(user.Id, TotpCodes.Current(setup.Secret), null, default));
        Assert.True(await gateway.VerifyAsync(user.Id, " ", recovery[0], default));
        Assert.False(await gateway.VerifyAsync(user.Id, TotpCodes.Wrong(setup.Secret), recovery[0], default));
        Assert.False(await gateway.VerifyAsync(user.Id, null, null, default));
        Assert.Equal(10, (await gateway.RegenerateRecoveryCodesAsync(user.Id, default)).Count);

        await gateway.DisableAsync(user.Id, default);

        Assert.False((await gateway.GetStateAsync(user.Id, default)).Enabled);
        _ = await Assert.ThrowsAsync<InvalidOperationException>(() => gateway.GetStateAsync(Guid.NewGuid(), default));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => gateway.ConfirmTotpAsync(user.Id, null!, default));
    }

    [Fact]
    public async Task InvitedAccounts_AreCreatedAndAdoptTheirFirstCompany()
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var services = scope.ServiceProvider;
        using var global = services.GetRequiredService<ITenantProvider>().BeginGlobalScope();
        var gateway = services.GetRequiredService<IInvitationAccountGateway>();
        var context = services.GetRequiredService<ApplicationDbContext>();
        var tenant = await TenantAsync(context);

        var alone = await gateway.CreateAsync(new NewAccountRequest(Unique(), "Ada", null, null, Password, Guid.Empty, EmailConfirmed: true), default);
        var member = await gateway.CreateAsync(new NewAccountRequest(Unique(), "Bea", "Bea", "B", Password, tenant, EmailConfirmed: false), default);
        var refused = await gateway.CreateAsync(new NewAccountRequest(Unique(), "Cy", null, null, "short", tenant, EmailConfirmed: false), default);
        await gateway.AdoptTenantIfNoneAsync(alone.UserId!.Value, tenant, default);
        await gateway.AdoptTenantIfNoneAsync(member.UserId!.Value, Guid.NewGuid(), default);
        await gateway.AdoptTenantIfNoneAsync(Guid.NewGuid(), tenant, default);

        Assert.Null(refused.UserId);
        Assert.NotEmpty(refused.Errors);
        var ids = new[] { alone.UserId.Value, member.UserId.Value };
        Assert.All(await context.Users.Where(u => ids.Contains(u.Id)).ToListAsync(), u => Assert.Equal(tenant, u.ActiveTenantId));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => gateway.CreateAsync(null!, default));
    }

    [Fact]
    public async Task SecondFactors_AreEnrolledConfirmedAndRemoved()
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var services = scope.ServiceProvider;
        using var global = services.GetRequiredService<ITenantProvider>().BeginGlobalScope();
        var gateway = services.GetRequiredService<IFactorAccountGateway>();
        var users = services.GetRequiredService<UserManager<ApplicationUser>>();
        var user = await AddAsync(users, Password);
        _ = await users.SetLockoutEndDateAsync(user, DateTimeOffset.UtcNow.AddYears(20));

        await gateway.StartSmsEnrolmentAsync(user.Id, " +41790000000 ", default);
        var started = await gateway.FindAsync(user.Id, default);
        await gateway.ConfirmAsync(user.Id, FactorMethods.Sms, default);
        await gateway.ConfirmAsync(user.Id, FactorMethods.Email, default);
        var confirmed = await gateway.FindByEmailAsync(user.Email!, default);
        await gateway.RemoveAsync(user.Id, FactorMethods.Sms, default);
        await gateway.RemoveAsync(user.Id, FactorMethods.Email, default);
        var removed = await gateway.FindAsync(user.Id, default);

        Assert.Equal(("+41790000000", false, true), (started?.SmsPhone, started?.SmsFactorEnabled, started?.IsLockedOut));
        Assert.Equal((true, true), (confirmed?.SmsFactorEnabled, confirmed?.EmailFactorEnabled));
        Assert.Equal((null, false, false), (removed?.SmsPhone, removed?.SmsFactorEnabled, removed?.EmailFactorEnabled));
        Assert.Null(await gateway.FindAsync(Guid.NewGuid(), default));
        Assert.Null(await gateway.FindByEmailAsync("nobody@gateway.test", default));
        _ = await Assert.ThrowsAsync<InvalidOperationException>(() => gateway.ConfirmAsync(Guid.NewGuid(), FactorMethods.Sms, default));
        _ = await Assert.ThrowsAsync<ArgumentException>(() => gateway.StartSmsEnrolmentAsync(user.Id, " ", default));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => gateway.FindByEmailAsync(null!, default));
    }

    [Fact]
    public async Task SingleSignOn_ProvisionsOnlyWhenAllowed()
    {
        await using var scope = factory.Services.CreateAsyncScope();
        var services = scope.ServiceProvider;
        using var global = services.GetRequiredService<ITenantProvider>().BeginGlobalScope();
        var gateway = services.GetRequiredService<ISsoAccountGateway>();
        var context = services.GetRequiredService<ApplicationDbContext>();
        var tenant = await TenantAsync(context);
        var other = await TenantAsync(context);
        var mail = Unique();
        var identity = new SsoIdentity(mail, " ", []);

        var unknown = await RefusedAsync(gateway, tenant, identity, provision: false);
        var invalid = await RefusedAsync(gateway, tenant, new SsoIdentity("no-address", null, []), provision: true);
        var id = await gateway.ResolveAsync(tenant, identity, role: null, provision: true, syncRole: true, default);
        _ = await context.SaveChangesAsync();
        var outsider = await RefusedAsync(gateway, other, identity, provision: false);
        var synced = await gateway.ResolveAsync(tenant, identity, "admin", provision: false, syncRole: true, default);
        _ = await context.SaveChangesAsync();

        Assert.Equal(("sso_not_provisioned", "sso_provisioning_failed", "sso_not_provisioned"), (unknown, invalid, outsider));
        Assert.Equal(id, synced);
        var membership = await context.TenantMemberships.SingleAsync(m => m.UserId == id && m.TenantId == tenant);
        var user = await context.Users.SingleAsync(u => u.Id == id);
        Assert.Equal(("admin", mail.Split('@')[0], (Guid?)tenant), (membership.Role, user.Name, user.ActiveTenantId));

        // The owner keeps the role, and an account without a current company takes this one.
        membership.ChangeRole(TenantRoles.Owner);
        user.ActiveTenantId = null;
        _ = await context.SaveChangesAsync();
        _ = await gateway.ResolveAsync(tenant, identity, "admin", provision: false, syncRole: true, default);
        Assert.Equal((TenantRoles.Owner, (Guid?)tenant), (membership.Role, user.ActiveTenantId));

        membership.Suspend(DateTime.UtcNow);
        _ = await context.SaveChangesAsync();
        Assert.Equal("sso_account_suspended", await RefusedAsync(gateway, tenant, identity, provision: false));
        user.IsActive = false;
        _ = await context.SaveChangesAsync();
        Assert.Equal("sso_account_inactive", await RefusedAsync(gateway, tenant, identity, provision: false));

        var named = await gateway.ResolveAsync(tenant, new SsoIdentity(Unique(), " Named ", []), "admin", provision: true, syncRole: false, default);
        Assert.Equal("Named", (await context.Users.SingleAsync(u => u.Id == named)).Name);
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => gateway.ResolveAsync(tenant, null!, null, provision: true, syncRole: true, default));
    }

    private static string Unique() => $"person-{Guid.NewGuid():N}@gateway.test";

    private static async Task<string> RefusedAsync(ISsoAccountGateway gateway, Guid tenant, SsoIdentity identity, bool provision) =>
        (await Assert.ThrowsAsync<ForbiddenAccessException>(() => gateway.ResolveAsync(tenant, identity, null, provision, syncRole: true, default))).Code;

    private static async Task<ApplicationUser> AddAsync(UserManager<ApplicationUser> users, string? password)
    {
        var mail = Unique();
        var user = new ApplicationUser { UserName = mail, Email = mail, Name = "Person" };
        var created = password is null ? await users.CreateAsync(user) : await users.CreateAsync(user, password);
        Assert.True(created.Succeeded);
        return user;
    }

    private static async Task<Guid> TenantAsync(ApplicationDbContext context)
    {
        var tenant = new Tenant("Gateway", "Gateway Ltd");
        _ = context.Add(tenant);
        _ = await context.SaveChangesAsync();
        return tenant.Id;
    }
}

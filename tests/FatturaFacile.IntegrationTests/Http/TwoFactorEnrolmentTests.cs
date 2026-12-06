// <copyright file="TwoFactorEnrolmentTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class TwoFactorEnrolmentTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Base = AuthFlowSupport.TwoFactorBase;

    [Fact]
    public async Task Anonymous_IsUnauthorized()
    {
        using var client = factory.CreateHttpsClient(handleCookies: false);

        using var status = await client.GetAtAsync(Base);
        using var enable = await client.PostAsJsonAsync(Base + "/enable", new { current_password = TestData.Password });
        using var confirm = await client.PostAsJsonAsync(Base + "/confirm", new { code = "123456" });
        using var devices = await client.GetAtAsync(Base + "/trusted-devices");

        Assert.Equal(HttpStatusCode.Unauthorized, status.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, enable.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, confirm.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, devices.StatusCode);
    }

    [Fact]
    public async Task Status_StartsDisabled()
    {
        var world = await factory.SeedIamWorldAsync("2fa-status");
        using var client = await factory.CreateBearerClientAsync(world.MemberEmail);

        var status = await client.GetDataAsync(Base);

        Assert.False(status.GetProperty("enabled").GetBoolean());
        Assert.False(status.GetProperty("setup_pending").GetBoolean());
        Assert.Equal(0, status.GetProperty("recovery_codes_remaining").GetInt32());
    }

    [Fact]
    public async Task Enable_RequiresTheCurrentPassword()
    {
        var world = await factory.SeedIamWorldAsync("2fa-pw");
        using var client = await factory.CreateBearerClientAsync(world.MemberEmail);

        using var wrong = await client.PostAsJsonAsync(Base + "/enable", new { current_password = "wrong" });
        using var missing = await client.PostAsJsonAsync("/api/v1/auth/2fa/totp", new { });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrong.StatusCode);
        Assert.True((await wrong.ReadJsonAsync()).HasError("current_password"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, missing.StatusCode);
    }

    [Fact]
    public async Task Enrolment_ConfirmsWithATotpCode_AndIssuesRecoveryCodes()
    {
        var world = await factory.SeedIamWorldAsync("2fa-enrol");
        using var client = await factory.CreateBearerClientAsync(world.MemberEmail);

        using var confirmBeforeSetup = await client.PostAsJsonAsync(Base + "/confirm", new { code = "123456" });
        using var enable = await client.PostAsJsonAsync("/api/v1/auth/2fa/totp", new { current_password = TestData.Password });
        var setup = (await enable.ReadJsonAsync()).GetProperty("data");
        var secret = setup.GetProperty("secret").GetString()!;
        var pending = await client.GetDataAsync(Base);
        using var wrongCode = await client.PostAsJsonAsync("/api/v1/auth/2fa/totp/confirm", new { code = TotpCodes.Wrong(secret) });
        using var emptyCode = await client.PostAsJsonAsync(Base + "/confirm", new { });
        var enrolment = await client.EnrolTwoFactorAsync();
        var enabled = await client.GetDataAsync(Base);
        using var again = await client.PostAsJsonAsync(Base + "/enable", new { current_password = TestData.Password });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, confirmBeforeSetup.StatusCode);
        Assert.Equal("two_factor_not_pending", (await confirmBeforeSetup.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.OK, enable.StatusCode);
        Assert.StartsWith("otpauth://totp/", setup.GetProperty("otpauth_url").GetString(), StringComparison.Ordinal);
        Assert.True(pending.GetProperty("setup_pending").GetBoolean());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongCode.StatusCode);
        Assert.True((await wrongCode.ReadJsonAsync()).HasError("code"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, emptyCode.StatusCode);
        Assert.Equal(10, enrolment.RecoveryCodes.Count);
        Assert.True(enabled.GetProperty("enabled").GetBoolean());
        Assert.Equal(10, enabled.GetProperty("recovery_codes_remaining").GetInt32());
        Assert.Equal("totp", enabled.GetProperty("methods")[0].GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
        Assert.Equal("two_factor_already_enabled", (await again.ReadJsonAsync()).GetProperty("code").GetString());
    }

    [Fact]
    public async Task RecoveryCodes_CanBeRegeneratedOnlyWithThePasswordAndWhenEnabled()
    {
        var world = await factory.SeedIamWorldAsync("2fa-codes");
        using var client = await factory.CreateBearerClientAsync(world.MemberEmail);

        using var notEnabled = await client.PostAsJsonAsync(Base + "/recovery-codes", new { current_password = TestData.Password });
        var enrolment = await client.EnrolTwoFactorAsync();
        using var wrong = await client.PostAsJsonAsync(Base + "/recovery-codes", new { current_password = "wrong" });
        using var fresh = await client.PostAsJsonAsync(Base + "/recovery-codes", new { current_password = TestData.Password });
        var codes = (await fresh.ReadJsonAsync()).GetProperty("data").GetProperty("recovery_codes");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, notEnabled.StatusCode);
        Assert.Equal("two_factor_not_enabled", (await notEnabled.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrong.StatusCode);
        Assert.Equal(HttpStatusCode.OK, fresh.StatusCode);
        Assert.Equal(10, codes.GetArrayLength());
        Assert.NotEqual(enrolment.RecoveryCodes[0], codes[0].GetString());
    }

    [Fact]
    public async Task Disable_RequiresAValidCode_AndAcceptsTotpOrRecoveryCodes()
    {
        var world = await factory.SeedIamWorldAsync("2fa-disable");
        using var client = await factory.CreateBearerClientAsync(world.MemberEmail);

        using var notEnabled = await client.PostAsJsonAsync(Base + "/disable", new { code = "123456" });
        var enrolment = await client.EnrolTwoFactorAsync();
        using var wrong = await client.PostAsJsonAsync(Base + "/disable", new { code = TotpCodes.Wrong(enrolment.Secret) });
        using var missing = await client.PostAsJsonAsync(Base + "/disable", new { });
        using var byTotp = await client.PostAsJsonAsync(Base + "/disable", new { code = TotpCodes.Current(enrolment.Secret) });
        var afterTotp = await client.GetDataAsync(Base);
        var second = await client.EnrolTwoFactorAsync();
        using var byRecovery = await client.PostAsJsonAsync(Base + "/disable", new { recovery_code = second.RecoveryCodes[0] });
        var afterRecovery = await client.GetDataAsync(Base);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, notEnabled.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrong.StatusCode);
        Assert.True((await wrong.ReadJsonAsync()).HasError("code"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, missing.StatusCode);
        Assert.Equal(HttpStatusCode.OK, byTotp.StatusCode);
        Assert.False(afterTotp.GetProperty("enabled").GetBoolean());
        Assert.Equal(HttpStatusCode.OK, byRecovery.StatusCode);
        Assert.False(afterRecovery.GetProperty("enabled").GetBoolean());
    }

    [Fact]
    public async Task Disable_IsForbiddenWhenThePolicyRequiresTwoFactor()
    {
        var world = await factory.SeedIamWorldAsync("2fa-required");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var enrolment = await client.EnrolTwoFactorAsync();
        using var require = await client.PutAsJsonAsync("/api/v1/settings/security/two-factor", new { require_two_factor = true });

        using var disable = await client.PostAsJsonAsync(Base + "/disable", new { code = TotpCodes.Current(enrolment.Secret) });
        var status = await client.GetDataAsync(Base);

        Assert.Equal(HttpStatusCode.OK, require.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, disable.StatusCode);
        Assert.Equal("two_factor_required", (await disable.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.True(status.GetProperty("required_by_policy").GetBoolean());
        Assert.True(status.GetProperty("enabled").GetBoolean());
    }

    [Fact]
    public async Task Enable_ReplaysTheStoredResponseForTheSameIdempotencyKey()
    {
        var world = await factory.SeedIamWorldAsync("2fa-idem");
        using var client = await factory.CreateBearerClientAsync(world.MemberEmail);
        var key = Guid.NewGuid().ToString("N");
        var body = new { current_password = TestData.Password };

        using var first = await client.PostIdempotentAsync(Base + "/enable", body, key);
        using var replay = await client.PostIdempotentAsync(Base + "/enable", body, key);
        using var reused = await client.PostIdempotentAsync(Base + "/enable", new { current_password = "another" }, key);

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal("true", replay.Headers.GetValues("Idempotent-Replayed").Single());
        Assert.Equal(
            (await first.ReadJsonAsync()).GetProperty("data").GetProperty("secret").GetString(),
            (await replay.ReadJsonAsync()).GetProperty("data").GetProperty("secret").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, reused.StatusCode);
        Assert.Equal("idempotency_key_reused", (await reused.ReadJsonAsync()).GetProperty("code").GetString());
    }

    [Fact]
    public async Task CookieSession_WithoutCsrfToken_IsRejectedWith419()
    {
        var world = await factory.SeedIamWorldAsync("2fa-419");
        using var client = factory.CreateHttpsClient();
        var token = await client.LoginWithCookieAsync(world.MemberEmail);

        using var withoutToken = await client.PostAsJsonAsync(Base + "/enable", new { current_password = TestData.Password });
        using var request = new HttpRequestMessage(HttpMethod.Post, Base + "/enable") { Content = JsonContent.Create(new { current_password = TestData.Password }) };
        request.Headers.Add(ApiClientExtensions.XsrfHeader, token);
        using var withToken = await client.SendAsync(request);

        Assert.Equal(419, (int)withoutToken.StatusCode);
        Assert.Equal(HttpStatusCode.OK, withToken.StatusCode);
    }

    [Fact]
    public async Task TrustedDevices_AreListedAndRevokedPerUser()
    {
        var world = await factory.SeedIamWorldAsync("2fa-devices");
        var memberDevice = await factory.SeedTrustedDeviceAsync(world.MemberId);
        var ownerDevice = await factory.SeedTrustedDeviceAsync(world.OwnerId);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var memberList = await member.GetDataAsync(Base + "/trusted-devices");
        using var foreign = await member.DeleteAtAsync($"{Base}/trusted-devices/{ownerDevice}");
        using var unknown = await member.DeleteAtAsync($"{Base}/trusted-devices/{Guid.NewGuid()}");
        var ownerList = await owner.GetDataAsync(Base + "/trusted-devices");
        using var own = await member.DeleteAtAsync($"{Base}/trusted-devices/{memberDevice}");
        var emptied = await member.GetDataAsync(Base + "/trusted-devices");
        using var revokeAll = await owner.DeleteAtAsync(Base + "/trusted-devices");

        Assert.Equal(1, memberList.GetArrayLength());
        Assert.Equal(memberDevice.ToString(), memberList[0].GetProperty("id").GetString());
        Assert.Equal(HttpStatusCode.NotFound, foreign.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(1, ownerList.GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, own.StatusCode);
        Assert.Equal(0, emptied.GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, revokeAll.StatusCode);
        Assert.Equal(1, (await revokeAll.ReadJsonAsync()).GetProperty("data").GetProperty("revoked").GetInt32());
    }
}

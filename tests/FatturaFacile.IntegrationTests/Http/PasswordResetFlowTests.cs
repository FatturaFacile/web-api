// <copyright file="PasswordResetFlowTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class PasswordResetFlowTests(AuthFlowFactory factory) : IClassFixture<AuthFlowFactory>
{
    private const string Forgot = "/api/v1/auth/forgot-password";
    private const string Validate = "/api/v1/auth/validate-reset-token";
    private const string Reset = "/api/v1/auth/reset-password";
    private const string Change = "/api/v1/auth/password";

    [Fact]
    public async Task ForgotPassword_AlwaysAnswersOk_AndOnlySendsMailToKnownAccounts()
    {
        var world = await factory.SeedIamWorldAsync("pw-forgot");
        using var client = factory.CreateHttpsClient(handleCookies: false);

        using var known = await client.PostAsJsonAsync(Forgot, new { email = world.MemberEmail });
        using var unknown = await client.PostAsJsonAsync("/api/v1/auth/resend-reset-password-email", new { email = "nobody-" + Guid.NewGuid().ToString("N") + "@api.test" });
        using var invalid = await client.PostAsJsonAsync(Forgot, new { email = "not-an-email" });

        Assert.Equal(HttpStatusCode.OK, known.StatusCode);
        Assert.Equal(HttpStatusCode.OK, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.True((await invalid.ReadJsonAsync()).HasError("email"));
        Assert.Single(factory.Mailer.To(world.MemberEmail, AuthMailKind.PasswordReset));
    }

    [Fact]
    public async Task ValidateResetToken_ReportsInvalidMissingExpiredAndUsableTokens()
    {
        var world = await factory.SeedIamWorldAsync("pw-validate");
        using var client = factory.CreateHttpsClient(handleCookies: false);
        using var forgot = await client.PostAsJsonAsync(Forgot, new { email = world.MemberEmail });
        var live = factory.Mailer.LastToken(world.MemberEmail, AuthMailKind.PasswordReset);
        // Seeded after the request: asking for a link closes the earlier ones, expired or not
        var expired = await factory.SeedResetTokenAsync(world.MemberId, DateTime.UtcNow.AddHours(-1));

        using var unknown = await client.GetAtAsync(Validate + "?token=does-not-exist");
        using var missing = await client.GetAtAsync(Validate);
        using var gone = await client.GetAtAsync(Validate + "?token=" + expired);
        using var ok = await client.GetAtAsync(Validate + "?token=" + live);

        Assert.Equal(HttpStatusCode.BadRequest, unknown.StatusCode);
        Assert.Equal("reset_token_invalid", (await unknown.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, missing.StatusCode);
        Assert.Equal(HttpStatusCode.Gone, gone.StatusCode);
        Assert.Equal("reset_token_expired", (await gone.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.OK, ok.StatusCode);
    }

    [Fact]
    public async Task RequestingASecondLink_InvalidatesTheFirst()
    {
        var world = await factory.SeedIamWorldAsync("pw-second");
        using var client = factory.CreateHttpsClient(handleCookies: false);

        using var first = await client.PostAsJsonAsync(Forgot, new { email = world.MemberEmail });
        var firstToken = factory.Mailer.LastToken(world.MemberEmail, AuthMailKind.PasswordReset);
        using var second = await client.PostAsJsonAsync(Forgot, new { email = world.MemberEmail });
        using var stale = await client.GetAtAsync(Validate + "?token=" + firstToken);

        Assert.Equal(HttpStatusCode.OK, second.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, stale.StatusCode);
    }

    [Fact]
    public async Task ResetPassword_ChangesThePassword_AndTheTokenIsSingleUse()
    {
        var world = await factory.SeedIamWorldAsync("pw-reset");
        using var client = factory.CreateHttpsClient(handleCookies: false);
        using var forgot = await client.PostAsJsonAsync(Forgot, new { email = world.MemberEmail });
        var token = factory.Mailer.LastToken(world.MemberEmail, AuthMailKind.PasswordReset);

        using var reset = await client.PostAsJsonAsync(Reset, new { token, password = AuthFlowSupport.NewPassword, password_confirmation = AuthFlowSupport.NewPassword });
        using var replay = await client.PostAsJsonAsync(Reset, new { token, password = AuthFlowSupport.NewPassword, password_confirmation = AuthFlowSupport.NewPassword });

        Assert.Equal(HttpStatusCode.OK, reset.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, replay.StatusCode);
        Assert.Equal("reset_token_invalid", (await replay.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.Unauthorized, await factory.LoginStatusAsync(world.MemberEmail, TestData.Password));
        Assert.Equal(HttpStatusCode.OK, await factory.LoginStatusAsync(world.MemberEmail, AuthFlowSupport.NewPassword));
    }

    [Fact]
    public async Task ResetPassword_RejectsWeakMismatchedAndExpiredRequests()
    {
        var world = await factory.SeedIamWorldAsync("pw-reset-422");
        using var client = factory.CreateHttpsClient(handleCookies: false);
        using var forgot = await client.PostAsJsonAsync(Forgot, new { email = world.MemberEmail });
        var token = factory.Mailer.LastToken(world.MemberEmail, AuthMailKind.PasswordReset);
        var expired = await factory.SeedResetTokenAsync(world.MemberId, DateTime.UtcNow.AddMinutes(-5));

        using var weak = await client.PostAsJsonAsync(Reset, new { token, password = "short", password_confirmation = "short" });
        using var mismatch = await client.PostAsJsonAsync(Reset, new { token, password = AuthFlowSupport.NewPassword, password_confirmation = "different" });
        using var empty = await client.PostAsJsonAsync(Reset, new { });
        using var late = await client.PostAsJsonAsync(Reset, new { token = expired, password = AuthFlowSupport.NewPassword, password_confirmation = AuthFlowSupport.NewPassword });
        using var unknown = await client.PostAsJsonAsync(Reset, new { token = "does-not-exist", password = AuthFlowSupport.NewPassword, password_confirmation = AuthFlowSupport.NewPassword });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, weak.StatusCode);
        Assert.True((await weak.ReadJsonAsync()).HasError("password"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, mismatch.StatusCode);
        Assert.True((await mismatch.ReadJsonAsync()).HasError("password"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.True((await empty.ReadJsonAsync()).HasError("token"));
        Assert.Equal(HttpStatusCode.Gone, late.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, unknown.StatusCode);
    }

    [Fact]
    public async Task ChangePassword_RequiresTheCurrentPasswordAndAMatchingNewOne()
    {
        var world = await factory.SeedIamWorldAsync("pw-change");
        using var client = await factory.CreateBearerClientAsync(world.MemberEmail);

        using var wrongCurrent = await client.PutAsJsonAsync(Change, new { current_password = "wrong", password = AuthFlowSupport.NewPassword, password_confirmation = AuthFlowSupport.NewPassword });
        using var mismatch = await client.PutAsJsonAsync(Change, new { current_password = TestData.Password, password = AuthFlowSupport.NewPassword, password_confirmation = "different" });
        using var same = await client.PutAsJsonAsync(Change, new { current_password = TestData.Password, password = TestData.Password, password_confirmation = TestData.Password });
        using var weak = await client.PutAsJsonAsync(Change, new { current_password = TestData.Password, password = "weakpass", password_confirmation = "weakpass" });
        using var changed = await client.PutAsJsonAsync(Change, new { current_password = TestData.Password, password = AuthFlowSupport.NewPassword, password_confirmation = AuthFlowSupport.NewPassword });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongCurrent.StatusCode);
        Assert.True((await wrongCurrent.ReadJsonAsync()).HasError("current_password"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, mismatch.StatusCode);
        Assert.True((await mismatch.ReadJsonAsync()).HasError("password"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, same.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, weak.StatusCode);
        Assert.Equal(HttpStatusCode.OK, changed.StatusCode);
        Assert.Equal(HttpStatusCode.OK, await factory.LoginStatusAsync(world.MemberEmail, AuthFlowSupport.NewPassword));
        Assert.Equal(HttpStatusCode.Unauthorized, await factory.LoginStatusAsync(world.MemberEmail, TestData.Password));
    }

    [Fact]
    public async Task Anonymous_CannotChangeThePasswordOrReadThePolicy()
    {
        using var client = factory.CreateHttpsClient(handleCookies: false);

        using var change = await client.PutAsJsonAsync(Change, new { current_password = "x", password = "y", password_confirmation = "y" });
        using var policy = await client.GetAtAsync("/api/v1/auth/password-policy");

        Assert.Equal(HttpStatusCode.Unauthorized, change.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, policy.StatusCode);
    }

    [Fact]
    public async Task PasswordPolicy_IsReadableByTheUser_AndTheRulesArePublic()
    {
        var world = await factory.SeedIamWorldAsync("pw-policy");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        var policy = await client.GetDataAsync("/api/v1/auth/password-policy");
        using var publicRules = await anonymous.GetAtAsync("/api/v1/auth/password-policy/rules");
        using var tenantRules = await anonymous.GetAtAsync($"/api/v1/auth/password-policy/rules?tenant_id={world.TenantId}");

        Assert.Equal(10, policy.GetProperty("min_length").GetInt32());
        Assert.Contains("min_length", policy.GetProperty("rules").EnumerateArray().Select(r => r.GetString()));
        Assert.Equal(HttpStatusCode.OK, publicRules.StatusCode);
        Assert.Equal(HttpStatusCode.OK, tenantRules.StatusCode);
    }

    [Fact]
    public async Task PasswordCheck_ScoresCandidatesAndValidatesTheInput()
    {
        using var client = factory.CreateHttpsClient(handleCookies: false);

        using var weak = await client.PostAsJsonAsync("/api/v1/auth/password-policy/check", new { password = "abc" });
        using var strong = await client.PostAsJsonAsync("/api/v1/auth/password-policy/check", new { password = AuthFlowSupport.NewPassword });
        using var tooLong = await client.PostAsJsonAsync("/api/v1/auth/password-policy/check", new { password = new string('a', 300) });
        using var badEmail = await client.PostAsJsonAsync("/api/v1/auth/password-policy/check", new { password = "abc", email = "nope" });

        Assert.False((await weak.ReadJsonAsync()).GetProperty("data").GetProperty("valid").GetBoolean());
        Assert.True((await strong.ReadJsonAsync()).GetProperty("data").GetProperty("valid").GetBoolean());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooLong.StatusCode);
        Assert.True((await tooLong.ReadJsonAsync()).HasError("password"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badEmail.StatusCode);
    }
}

// <copyright file="TwoFactorChallengeTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Net.Http.Headers;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class TwoFactorChallengeTests(ChallengeFlowFactory factory) : IClassFixture<ChallengeFlowFactory>
{
    private const string Login = "/api/v1/auth/login";

    public static TheoryData<string> ChallengePaths =>
    [
        "/api/v1/auth/two-factor-challenge",
        "/api/v1/auth/2fa/challenge",
    ];

    [Fact]
    public async Task Login_WithoutASecondFactor_StillReturnsTokens()
    {
        var world = await factory.SeedIamWorldAsync("ch-plain");
        using var client = factory.CreateHttpsClient(handleCookies: false);

        var tokens = await client.LoginBearerAsync(world.MemberEmail);

        Assert.False(string.IsNullOrEmpty(tokens.GetProperty("accessToken").GetString()));
    }

    [Fact]
    public async Task Login_WithASecondFactor_ReturnsAChallengeInsteadOfTokens()
    {
        var enrolment = await EnrolOwnerAsync("ch-start");
        using var client = factory.CreateHttpsClient(handleCookies: false);

        using var response = await client.PostAsJsonAsync(Login, new { email = enrolment.Email, password = TestData.Password });
        var body = await response.ReadJsonAsync();
        var data = body.GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.True(body.GetProperty("success").GetBoolean());
        Assert.True(data.GetProperty("two_factor_required").GetBoolean());
        Assert.Equal(64, data.GetProperty("challenge_token").GetString()!.Length);
        Assert.Equal("totp", data.GetProperty("methods")[0].GetString());
        Assert.Equal("bearer", data.GetProperty("token_mode").GetString());
        Assert.False(data.TryGetProperty("accessToken", out _));
    }

    [Fact]
    public async Task Login_WithAWrongPassword_KeepsTheIdentityBehaviour()
    {
        var enrolment = await EnrolOwnerAsync("ch-wrong");
        using var client = factory.CreateHttpsClient(handleCookies: false);

        using var response = await client.PostAsJsonAsync(Login, new { email = enrolment.Email, password = "wrong-password" });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Theory]
    [MemberData(nameof(ChallengePaths))]
    public async Task Challenge_WithATotpCode_SignsInAndTheTokenWorks(string path)
    {
        var enrolment = await EnrolOwnerAsync("ch-totp");
        using var client = factory.CreateHttpsClient(handleCookies: false);
        var token = await StartAsync(client, enrolment.Email);

        using var response = await client.PostAsJsonAsync(path, new { challenge_token = token, code = TotpCodes.Current(enrolment.Secret) });
        var tokens = await response.ReadJsonAsync();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", tokens.GetProperty("accessToken").GetString());
        using var profile = await client.GetAtAsync("/api/v1/auth/profile");
        using var replay = await client.PostAsJsonAsync(path, new { challenge_token = token, code = TotpCodes.Current(enrolment.Secret) });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Bearer", tokens.GetProperty("tokenType").GetString());
        Assert.Equal(HttpStatusCode.OK, profile.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, replay.StatusCode);
    }

    [Fact]
    public async Task Challenge_WithARecoveryCode_WorksOnlyOnce()
    {
        var enrolment = await EnrolOwnerAsync("ch-recovery");
        using var client = factory.CreateHttpsClient(handleCookies: false);
        var first = await StartAsync(client, enrolment.Email);
        var second = await StartAsync(client, enrolment.Email);
        var recovery = enrolment.RecoveryCodes[0];

        using var accepted = await client.PostAsJsonAsync("/api/v1/auth/two-factor-challenge", new { challenge_token = first, recovery_code = recovery });
        using var reused = await client.PostAsJsonAsync("/api/v1/auth/two-factor-challenge", new { challenge_token = second, recovery_code = recovery });

        Assert.Equal(HttpStatusCode.OK, accepted.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, reused.StatusCode);
        Assert.True((await reused.ReadJsonAsync()).HasError("recovery_code"));
    }

    [Fact]
    public async Task Challenge_WithWrongCodes_IsExhaustedAfterFiveAttempts()
    {
        var enrolment = await EnrolOwnerAsync("ch-exhaust");
        using var client = factory.CreateHttpsClient(handleCookies: false);
        var token = await StartAsync(client, enrolment.Email);

        for (var attempt = 1; attempt < 5; attempt++)
        {
            using var wrong = await client.PostAsJsonAsync("/api/v1/auth/two-factor-challenge", new { challenge_token = token, code = "000000" });
            Assert.Equal(HttpStatusCode.UnprocessableEntity, wrong.StatusCode);
            Assert.True((await wrong.ReadJsonAsync()).HasError("code"));
        }

        using var exhausted = await client.PostAsJsonAsync("/api/v1/auth/two-factor-challenge", new { challenge_token = token, code = "000000" });
        using var afterwards = await client.PostAsJsonAsync("/api/v1/auth/two-factor-challenge", new { challenge_token = token, code = TotpCodes.Current(enrolment.Secret) });

        Assert.Equal(HttpStatusCode.Forbidden, exhausted.StatusCode);
        Assert.Equal("two_factor_challenge_exhausted", (await exhausted.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, afterwards.StatusCode);
        Assert.True((await afterwards.ReadJsonAsync()).HasError("challenge_token"));
    }

    [Fact]
    public async Task Challenge_WithInvalidInput_ReturnsValidationErrors()
    {
        var enrolment = await EnrolOwnerAsync("ch-422");
        using var client = factory.CreateHttpsClient(handleCookies: false);
        var token = await StartAsync(client, enrolment.Email);

        using var unknown = await client.PostAsJsonAsync("/api/v1/auth/two-factor-challenge", new { challenge_token = new string('a', 64), code = "123456" });
        using var shortToken = await client.PostAsJsonAsync("/api/v1/auth/two-factor-challenge", new { challenge_token = "abc", code = "123456" });
        using var noAnswer = await client.PostAsJsonAsync("/api/v1/auth/two-factor-challenge", new { challenge_token = token });
        using var webauthnOnly = await client.PostAsJsonAsync("/api/v1/auth/two-factor-challenge", new { challenge_token = token, webauthn = new { ceremony_id = "x", credential = new { } } });
        using var wrongMethod = await client.PostAsJsonAsync("/api/v1/auth/two-factor-challenge", new { challenge_token = token, email_code = "123456" });
        using var badPush = await client.PostAsJsonAsync("/api/v1/auth/two-factor-challenge", new { challenge_token = token, push = new { request_id = "nope" } });

        Assert.True((await unknown.ReadJsonAsync()).HasError("challenge_token"));
        Assert.True((await shortToken.ReadJsonAsync()).HasError("challenge_token"));
        Assert.True((await noAnswer.ReadJsonAsync()).HasError("code"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, webauthnOnly.StatusCode);
        Assert.True((await wrongMethod.ReadJsonAsync()).HasError("email_code"));
        Assert.True((await badPush.ReadJsonAsync()).HasError("push.request_id"));
    }

    [Fact]
    public async Task Challenge_WithRememberDevice_ReturnsATrustedDeviceTokenThatSkipsTheNextChallenge()
    {
        var enrolment = await EnrolOwnerAsync("ch-trust");
        using var client = factory.CreateHttpsClient(handleCookies: false);
        var token = await StartAsync(client, enrolment.Email);

        using var response = await client.PostAsJsonAsync("/api/v1/auth/two-factor-challenge", new { challenge_token = token, code = TotpCodes.Current(enrolment.Secret), remember_device = true, device_name = "Office laptop" });
        var device = response.Headers.GetValues("X-Trusted-Device-Token").Single();
        using var skip = Request(Login, enrolment.Email, device);
        using var skipped = await client.SendAsync(skip);
        using var bad = Request(Login, enrolment.Email, new string('f', 64));
        using var challenged = await client.SendAsync(bad);
        var skippedBody = await skipped.ReadJsonAsync();
        var challengedBody = await challenged.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(64, device.Length);
        Assert.True(skippedBody.TryGetProperty("accessToken", out _));
        Assert.True(challengedBody.GetProperty("data").GetProperty("two_factor_required").GetBoolean());
    }

    [Fact]
    public async Task Challenge_OverTheCookieFlow_RequiresCsrfAndIssuesTheSession()
    {
        var enrolment = await EnrolOwnerAsync("ch-cookie");
        using var client = factory.CreateHttpsClient();
        var xsrf = await client.FetchXsrfTokenAsync();

        using var withoutToken = await client.PostAsJsonAsync(Login + "?useCookies=true", new { email = enrolment.Email, password = TestData.Password });
        using var start = new HttpRequestMessage(HttpMethod.Post, Login + "?useCookies=true") { Content = JsonContent.Create(new { email = enrolment.Email, password = TestData.Password }) };
        start.Headers.Add(ApiClientExtensions.XsrfHeader, xsrf);
        using var started = await client.SendAsync(start);
        var challenge = (await started.ReadJsonAsync()).GetProperty("data");
        using var answer = new HttpRequestMessage(HttpMethod.Post, "/api/v1/auth/two-factor-challenge?useCookies=true") { Content = JsonContent.Create(new { challenge_token = challenge.GetProperty("challenge_token").GetString(), code = TotpCodes.Current(enrolment.Secret) }) };
        using var missing = await client.PostAsJsonAsync("/api/v1/auth/two-factor-challenge?useCookies=true", new { challenge_token = "x", code = "1" });
        answer.Headers.Add(ApiClientExtensions.XsrfHeader, xsrf);
        using var answered = await client.SendAsync(answer);
        using var profile = await client.GetAtAsync("/api/v1/auth/profile");

        Assert.Equal(419, (int)withoutToken.StatusCode);
        Assert.Equal("cookie", challenge.GetProperty("token_mode").GetString());
        Assert.Equal(419, (int)missing.StatusCode);
        Assert.Equal(HttpStatusCode.OK, answered.StatusCode);
        Assert.Equal(HttpStatusCode.OK, profile.StatusCode);
    }

    [Fact]
    public async Task TenantPolicy_RestrictsTheMethodsOfTheChallenge()
    {
        var enrolment = await EnrolOwnerAsync("ch-policy");
        using var owner = await SignInAsync(enrolment);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var update = await owner.PutAsJsonAsync(IamTestSupport.Policy, new { two_factor = new { allowed_methods = new[] { "email" } } });
        using var login = await anonymous.PostAsJsonAsync(Login, new { email = enrolment.Email, password = TestData.Password });

        Assert.Equal(HttpStatusCode.OK, update.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, login.StatusCode);
    }

    [Fact]
    public async Task EmailFactor_IsEnrolledConfirmedAndAnswersTheChallenge()
    {
        var enrolment = await EnrolOwnerAsync("ch-email");
        using var owner = await SignInAsync(enrolment);
        const string Base = AuthFlowSupport.TwoFactorBase + "/email";

        using var enable = await owner.PostAsJsonAsync(Base + "/enable", new { current_password = TestData.Password });
        var enableBody = await enable.ReadJsonAsync();
        using var wrong = await owner.PostAsJsonAsync(Base + "/confirm", new { code = "000000" });
        var code = factory.Mailer.LastToken(enrolment.Email, Application.Iam.Common.AuthMailKind.TwoFactorCode);
        using var confirm = await owner.PostAsJsonAsync(Base + "/confirm", new { code });
        using var again = await owner.PostAsJsonAsync(Base + "/enable", new { current_password = TestData.Password });

        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var token = await StartAsync(anonymous, enrolment.Email);
        using var send = await anonymous.PostAsJsonAsync(AuthFlowSupport.TwoFactorBase + "/challenge/email", new { challenge_token = token });
        var loginCode = factory.Mailer.LastToken(enrolment.Email, Application.Iam.Common.AuthMailKind.TwoFactorCode);
        using var answer = await anonymous.PostAsJsonAsync("/api/v1/auth/two-factor-challenge", new { challenge_token = token, email_code = loginCode });

        Assert.Equal(HttpStatusCode.OK, enable.StatusCode);
        Assert.True(enableBody.GetProperty("data").GetProperty("pending").GetBoolean());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrong.StatusCode);
        Assert.Equal(HttpStatusCode.OK, confirm.StatusCode);
        Assert.True((await confirm.ReadJsonAsync()).GetProperty("data").GetProperty("enabled").GetBoolean());
        Assert.Equal("two_factor_method_already_enabled", (await again.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.OK, send.StatusCode);
        Assert.Equal(HttpStatusCode.OK, answer.StatusCode);
    }

    [Fact]
    public async Task EmailFactor_CanBeRemovedWithAnotherFactor()
    {
        var enrolment = await EnrolOwnerAsync("ch-email-off");
        using var owner = await SignInAsync(enrolment);
        const string Base = AuthFlowSupport.TwoFactorBase + "/email";
        using var enable = await owner.PostAsJsonAsync(Base + "/enable", new { current_password = TestData.Password });
        using var confirm = await owner.PostAsJsonAsync(Base + "/confirm", new { code = factory.Mailer.LastToken(enrolment.Email, Application.Iam.Common.AuthMailKind.TwoFactorCode) });

        using var invalid = await Delete(owner, Base, new { code = "000000" });
        using var removed = await Delete(owner, Base, new { code = TotpCodes.Current(enrolment.Secret) });
        using var notEnabled = await Delete(owner, Base, new { code = TotpCodes.Current(enrolment.Secret) });

        Assert.Equal(HttpStatusCode.OK, confirm.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.OK, removed.StatusCode);
        Assert.Equal("two_factor_method_not_enabled", (await notEnabled.ReadJsonAsync()).GetProperty("code").GetString());
    }

    [Fact]
    public async Task SmsFactor_ValidatesThePhoneAndAnswersTheChallenge()
    {
        var enrolment = await EnrolOwnerAsync("ch-sms");
        using var owner = await SignInAsync(enrolment);
        const string Base = AuthFlowSupport.TwoFactorBase + "/sms";
        var phone = "+4179" + System.Security.Cryptography.RandomNumberGenerator.GetInt32(1_000_000, 9_999_999).ToString(System.Globalization.CultureInfo.InvariantCulture);

        using var invalid = await owner.PostAsJsonAsync(Base + "/enable", new { current_password = TestData.Password, phone = "0791234567" });
        using var wrongPassword = await owner.PostAsJsonAsync(Base + "/enable", new { current_password = "nope", phone });
        using var sendBefore = await owner.PostAsJsonAsync(Base + "/send", new { });
        using var enable = await owner.PostAsJsonAsync(Base + "/enable", new { current_password = TestData.Password, phone });
        using var confirm = await owner.PostAsJsonAsync(Base + "/confirm", new { code = factory.Sms.LastCode(phone) });

        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var token = await StartAsync(anonymous, enrolment.Email);
        using var send = await anonymous.PostAsJsonAsync(AuthFlowSupport.TwoFactorBase + "/challenge/sms", new { challenge_token = token });
        using var answer = await anonymous.PostAsJsonAsync("/api/v1/auth/two-factor-challenge", new { challenge_token = token, sms_code = factory.Sms.LastCode(phone) });

        Assert.True((await invalid.ReadJsonAsync()).HasError("phone"));
        Assert.True((await wrongPassword.ReadJsonAsync()).HasError("current_password"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, sendBefore.StatusCode);
        Assert.Equal(HttpStatusCode.OK, enable.StatusCode);
        Assert.Equal(HttpStatusCode.OK, confirm.StatusCode);
        Assert.Equal(HttpStatusCode.OK, send.StatusCode);
        Assert.Equal(HttpStatusCode.OK, answer.StatusCode);
    }

    [Fact]
    public async Task ChallengeCodes_RefuseChannelsTheChallengeDoesNotOffer()
    {
        var enrolment = await EnrolOwnerAsync("ch-channel");
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var token = await StartAsync(anonymous, enrolment.Email);

        using var email = await anonymous.PostAsJsonAsync(AuthFlowSupport.TwoFactorBase + "/challenge/email", new { challenge_token = token });
        using var sms = await anonymous.PostAsJsonAsync(AuthFlowSupport.TwoFactorBase + "/challenge/sms", new { challenge_token = "short" });

        Assert.True((await email.ReadJsonAsync()).HasError("method"));
        Assert.True((await sms.ReadJsonAsync()).HasError("challenge_token"));
    }

    [Fact]
    public async Task FactorEnrolment_RequiresAuthenticationAndAKnownMethod()
    {
        var world = await factory.SeedIamWorldAsync("ch-auth");
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);

        using var unauthenticated = await anonymous.PostAsJsonAsync(AuthFlowSupport.TwoFactorBase + "/email/enable", new { current_password = TestData.Password });
        using var unknown = await member.PostAsJsonAsync(AuthFlowSupport.TwoFactorBase + "/carrier-pigeon/enable", new { current_password = TestData.Password });
        using var confirmWithoutCode = await member.PostAsJsonAsync(AuthFlowSupport.TwoFactorBase + "/email/confirm", new { });

        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, confirmWithoutCode.StatusCode);
    }

    [Fact]
    public async Task EmailEnable_ReplaysTheStoredResponseForTheSameIdempotencyKey()
    {
        var world = await factory.SeedIamWorldAsync("ch-idem");
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var key = Guid.NewGuid().ToString("N");
        var body = new { current_password = TestData.Password };
        var before = factory.Mailer.To(world.MemberEmail, Application.Iam.Common.AuthMailKind.TwoFactorCode).Count;

        using var first = await member.PostIdempotentAsync(AuthFlowSupport.TwoFactorBase + "/email/enable", body, key);
        using var second = await member.PostIdempotentAsync(AuthFlowSupport.TwoFactorBase + "/email/enable", body, key);

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.OK, second.StatusCode);
        Assert.Equal("true", second.Headers.GetValues("Idempotent-Replayed").Single());
        Assert.Equal(before + 1, factory.Mailer.To(world.MemberEmail, Application.Iam.Common.AuthMailKind.TwoFactorCode).Count);
    }

    [Fact]
    public async Task Challenge_IsIsolatedPerAccount()
    {
        var first = await EnrolOwnerAsync("ch-iso-a");
        var second = await EnrolOwnerAsync("ch-iso-b");
        using var client = factory.CreateHttpsClient(handleCookies: false);
        var token = await StartAsync(client, first.Email);

        using var crossed = await client.PostAsJsonAsync("/api/v1/auth/two-factor-challenge", new { challenge_token = token, code = TotpCodes.Current(second.Secret) });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, crossed.StatusCode);
    }

    private static HttpRequestMessage Request(string path, string email, string trustedDevice)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, path) { Content = JsonContent.Create(new { email, password = TestData.Password }) };
        request.Headers.Add("X-Trusted-Device-Token", trustedDevice);
        return request;
    }

    private static Task<HttpResponseMessage> Delete(HttpClient client, string path, object body)
    {
        var request = new HttpRequestMessage(HttpMethod.Delete, path) { Content = JsonContent.Create(body) };
        return client.SendAsync(request);
    }

    private static async Task<string> StartAsync(HttpClient client, string email)
    {
        using var response = await client.PostAsJsonAsync(Login, new { email, password = TestData.Password });
        response.EnsureSuccessStatusCode();
        var body = await response.ReadJsonAsync();
        return body.GetProperty("data").GetProperty("challenge_token").GetString()!;
    }

    private async Task<HttpClient> SignInAsync(EnrolledOwner enrolment)
    {
        // The owner has a second factor, so signing in answers the challenge
        var client = factory.CreateHttpsClient(handleCookies: false);
        var token = await StartAsync(client, enrolment.Email);
        using var response = await client.PostAsJsonAsync("/api/v1/auth/two-factor-challenge", new { challenge_token = token, code = TotpCodes.Current(enrolment.Secret) });
        var body = await response.ReadJsonAsync();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", body.GetProperty("accessToken").GetString());
        return client;
    }

    private async Task<EnrolledOwner> EnrolOwnerAsync(string label)
    {
        var world = await factory.SeedIamWorldAsync(label);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var enrolment = await client.EnrolTwoFactorAsync();
        return new EnrolledOwner(world.OwnerEmail, enrolment.Secret, enrolment.RecoveryCodes);
    }

    private sealed record EnrolledOwner(string Email, string Secret, IReadOnlyList<string> RecoveryCodes);
}

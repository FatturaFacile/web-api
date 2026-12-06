// <copyright file="EmailVerificationFlowTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class EmailVerificationFlowTests(AuthFlowFactory factory) : IClassFixture<AuthFlowFactory>
{
    private const string Resend = "/api/v1/auth/resend-verification-email";
    private const string Verify = "/api/v1/auth/verify-email";

    [Fact]
    public async Task Resend_AnswersAcceptedForEveryone_AndOnlyMailsUnverifiedAccounts()
    {
        var account = await factory.SeedUnverifiedAccountAsync("verify-resend");
        var world = await factory.SeedIamWorldAsync("verify-confirmed");
        using var client = factory.CreateHttpsClient(handleCookies: false);

        using var unverified = await client.PostAsJsonAsync(Resend, new { email = account.Email });
        using var confirmed = await client.PostAsJsonAsync(Resend, new { email = world.MemberEmail });
        using var unknown = await client.PostAsJsonAsync(Resend, new { email = "nobody-" + Guid.NewGuid().ToString("N") + "@api.test" });
        using var invalid = await client.PostAsJsonAsync(Resend, new { email = "nope" });

        Assert.Equal(HttpStatusCode.Accepted, unverified.StatusCode);
        Assert.Equal(HttpStatusCode.Accepted, confirmed.StatusCode);
        Assert.Equal(HttpStatusCode.Accepted, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.True((await invalid.ReadJsonAsync()).HasError("email"));
        Assert.Single(factory.Mailer.To(account.Email, AuthMailKind.EmailVerification));
        Assert.Empty(factory.Mailer.To(world.MemberEmail, AuthMailKind.EmailVerification));
    }

    [Fact]
    public async Task Verify_ConfirmsTheAddress_AndTheTokenIsSingleUse()
    {
        var account = await factory.SeedUnverifiedAccountAsync("verify-ok");
        using var client = factory.CreateHttpsClient(handleCookies: false);
        using var resend = await client.PostAsJsonAsync(Resend, new { email = account.Email });
        var token = factory.Mailer.LastToken(account.Email, AuthMailKind.EmailVerification);

        using var verified = await client.GetAtAsync(Verify + "?token=" + token);
        using var replay = await client.GetAtAsync(Verify + "?token=" + token);
        using var afterwards = await client.PostAsJsonAsync(Resend, new { email = account.Email });

        Assert.Equal(HttpStatusCode.OK, verified.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, replay.StatusCode);
        Assert.Equal("verification_token_invalid", (await replay.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.Accepted, afterwards.StatusCode);
        Assert.Single(factory.Mailer.To(account.Email, AuthMailKind.EmailVerification));
    }

    [Fact]
    public async Task Verify_RejectsMissingUnknownAndExpiredTokens()
    {
        var account = await factory.SeedUnverifiedAccountAsync("verify-bad");
        var expired = await factory.SeedVerificationTokenAsync(account.Id, DateTime.UtcNow.AddMinutes(-1));
        using var client = factory.CreateHttpsClient(handleCookies: false);

        using var missing = await client.GetAtAsync(Verify);
        using var unknown = await client.GetAtAsync(Verify + "?token=does-not-exist");
        using var gone = await client.GetAtAsync(Verify + "?token=" + expired);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, missing.StatusCode);
        Assert.True((await missing.ReadJsonAsync()).HasError("token"));
        Assert.Equal(HttpStatusCode.BadRequest, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.Gone, gone.StatusCode);
        Assert.Equal("verification_token_expired", (await gone.ReadJsonAsync()).GetProperty("code").GetString());
    }
}

// <copyright file="MobileAuthAndFeaturesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Net.Http.Headers;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class MobileAuthAndFeaturesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Pkce_FullFlow_IssuesATokenThatOpensTheBootstrap()
    {
        var world = await factory.SeedMobileWorldAsync("mob-pkce");
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var verifier = MobileTestSupport.NewVerifier();

        using var authorize = await anonymous.PkceAuthorizeAsync(world.MemberEmail, verifier);
        var code = (await authorize.ReadJsonAsync()).GetProperty("data").GetProperty("code").GetString()!;
        using var exchange = await anonymous.ExchangeAsync(code, verifier, "dev-pkce");
        var data = (await exchange.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, authorize.StatusCode);
        Assert.Equal(HttpStatusCode.Created, exchange.StatusCode);
        Assert.Equal(world.TenantId.ToString(), data.GetProperty("tenant_id").GetString());

        using var bearer = factory.CreateHttpsClient(handleCookies: false);
        bearer.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", data.GetProperty("access_token").GetString());
        var request = new HttpRequestMessage(HttpMethod.Get, MobileTestSupport.Root + "/bootstrap").WithDevice("dev-pkce");
        using var bootstrap = await bearer.SendAsync(request);
        Assert.Equal(HttpStatusCode.OK, bootstrap.StatusCode);
    }

    [Fact]
    public async Task Pkce_CodeIsSingleUse_AndTheVerifierMustMatch()
    {
        var world = await factory.SeedMobileWorldAsync("mob-pkce2");
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var verifier = MobileTestSupport.NewVerifier();
        using var authorize = await anonymous.PkceAuthorizeAsync(world.MemberEmail, verifier);
        var code = (await authorize.ReadJsonAsync()).GetProperty("data").GetProperty("code").GetString()!;

        using var wrong = await anonymous.ExchangeAsync(code, MobileTestSupport.NewVerifier(), "dev-pkce2");
        using var again = await anonymous.ExchangeAsync(code, verifier, "dev-pkce2");

        Assert.Equal(HttpStatusCode.BadRequest, wrong.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, again.StatusCode);
    }

    [Fact]
    public async Task Pkce_WithBadCredentials_IsUnauthorized_AndWithABadBody_IsUnprocessable()
    {
        var world = await factory.SeedMobileWorldAsync("mob-pkce3");
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var verifier = MobileTestSupport.NewVerifier();

        using var bad = await anonymous.PkceAuthorizeAsync(world.MemberEmail, verifier, "wrong-password");
        using var invalid = await anonymous.SendJsonAsync(HttpMethod.Post, MobileTestSupport.Root + "/auth/pkce/authorize", new { email = "not-an-email" });
        using var token = await anonymous.SendJsonAsync(HttpMethod.Post, MobileTestSupport.Root + "/auth/pkce/token", new { });

        Assert.Equal(HttpStatusCode.Unauthorized, bad.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, token.StatusCode);
    }

    [Fact]
    public async Task Bootstrap_ReturnsTheWorkspace_AndRequiresAuthentication()
    {
        var world = await factory.SeedMobileWorldAsync("mob-boot");
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);

        using var denied = await anonymous.GetAtAsync(MobileTestSupport.Root + "/bootstrap");
        using var ok = await member.GetAtAsync(MobileTestSupport.Root + "/bootstrap");

        Assert.Equal(HttpStatusCode.Unauthorized, denied.StatusCode);
        Assert.Equal(HttpStatusCode.OK, ok.StatusCode);
    }

    [Fact]
    public async Task Approvals_InboxIsEmpty_AndUnknownStepsAreNotFound()
    {
        var world = await factory.SeedMobileWorldAsync("mob-appr");
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        // Deciding needs a registered device
        _ = await member.RegisterDeviceAsync("dev-appr");

        using var inbox = await member.GetAtAsync(MobileTestSupport.Root + "/approvals");
        using var decide = await member.SendJsonAsync(HttpMethod.Post, $"{MobileTestSupport.Root}/approvals/{Guid.NewGuid()}/decision", new { decision = "approved", idempotency_key = Guid.NewGuid().ToString() });
        using var invalid = await member.SendJsonAsync(HttpMethod.Post, $"{MobileTestSupport.Root}/approvals/{Guid.NewGuid()}/decision", new { decision = "maybe" });
        using var forbidden = await denied.GetAtAsync(MobileTestSupport.Root + "/approvals");

        Assert.Equal(HttpStatusCode.OK, inbox.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, decide.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
    }

    [Fact]
    public async Task Payslips_Publish_StoresAPdfForAMember_AndRejectsInvalidUploads()
    {
        var world = await factory.SeedMobileWorldAsync("mob-pay");
        using var payroll = await factory.CreateBearerClientAsync(world.PayrollEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);

        using var created = await payroll.UploadPayslipAsync(world.MemberId);
        using var notPdf = await payroll.UploadPayslipAsync(world.MemberId, [1, 2, 3, 4, 5, 6]);
        using var unknownUser = await payroll.UploadPayslipAsync(Guid.NewGuid());
        using var forbidden = await member.UploadPayslipAsync(world.MemberId);

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, notPdf.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownUser.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
    }
}
